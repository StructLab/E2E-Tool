using GeoModel.Geometry;
using GeoModel.Rail;
using Microsoft.AspNetCore.Mvc;
using Model.Rail.TrackObjects;
using ModelToTtl;
using System.Reflection;
using System.Text.Json;
using VDS.RDF.Writing;

namespace E2Eapi.Controllers
{
    public class UpdateLocationRequest
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public double R { get; set; }
    }
    public class PropertyUpdateRequest
    {
        public string PropertyName { get; set; }
        public JsonElement Value { get; set; }
    }
    [ApiController]
    [Route("[controller]")]
    public class ModelController : ControllerBase
    {
        private readonly ILogger<ModelController> _logger;
        private readonly RailModel _railModel;
        private readonly TTLGraph _ttlGraph;
        public ModelController(ILogger<ModelController> logger, RailModel railModel, TTLGraph tTLGraph)
        {
            _logger = logger;
            _railModel = railModel;
            _ttlGraph = tTLGraph;
        }

        [HttpPut("{id}/property")]
        public IActionResult UpdateProperty(
        string id,
        [FromBody] PropertyUpdateRequest request)
        {
            var obj = _railModel.Tracks.SelectMany(x=>x.Objects).FirstOrDefault();

            if (obj == null)
                return NotFound($"Object with ID {id} not found.");

            var property = obj.GetType().GetProperty(
                request.PropertyName,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (property == null || !property.CanWrite)
                return BadRequest("Property not found or is not writable.");

            try
            {
                var value = JsonSerializer.Deserialize(
                    request.Value.GetRawText(),
                    property.PropertyType);

                property.SetValue(obj, value);

                return Ok(obj);
            }
            catch (Exception ex)
            {
                return BadRequest($"Invalid property value: {ex.Message}");
            }
        }
        [HttpGet("{id}/properties")]
        public IActionResult GetObjectProperties(string id)
        {
            var obj = _railModel.Tracks.SelectMany(x => x.Objects).FirstOrDefault();

            if (obj == null)
                return NotFound($"Object with ID {id} not found.");

            var properties = obj.GetType()
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
                .Select(p => new
                {
                    Name = p.Name,
                    Type = p.PropertyType.Name,
                    Value = p.GetValue(obj)
                });

            return Ok(properties);
        }
        [HttpGet("objects")]
        public IActionResult GetAllObjects()
        {
            var objects = _railModel.Tracks
                .SelectMany(x => x.Objects)
                .Select(obj => new
                {
                    Type = obj.GetType().Name,
                    Id = obj.Id,
                    Name = obj.Name,
                    Location = obj.Location
                });

            return Ok(objects);
        }
        [HttpGet("ttl")]
        public IActionResult GetTtl()
        {
            var writer = new CompressingTurtleWriter();

            using var stringWriter = new System.IO.StringWriter();
            writer.Save(_ttlGraph.G, stringWriter);

            return Content(stringWriter.ToString(), "text/turtle");
        }
        [HttpGet("tracks/points")]
        public IActionResult GetTracksWithPoints()
        {
            var tracks = _railModel.Tracks.Select(track => new
            {
                TrackId = track.Id,
                TrackName = track.Name,

                Points = track.Geometry.SamplePoints(1)
                    .Select((point, index) => new
                    {
                        Id = index,
                        Location = new
                        {
                            X = point.X,
                            Y = point.Y,
                            Z = point.Z
                        }
                    })
            });

            return Ok(tracks);
        }
        [HttpPut("objects/{id}/location")]
        public IActionResult UpdateObjectLocation(string id, [FromBody] UpdateLocationRequest request)
        {
            //var obj = _railModel.Tracks.SelectMany(x=>x.Objects).FirstOrDefault(x => x.Id.Equals(id));
            var obj = _railModel.Tracks.SelectMany(x=>x.Objects).FirstOrDefault(x => x is not MultiTrackObject);
            if (obj == null)
                return NotFound($"Object with ID {id} not found.");

            obj.Location = new Point3d(request.X, request.Y, request.Z);
            obj.Orientation = request.R;
            obj.Reattach(_railModel);

            return Ok();
        }
    }
}
