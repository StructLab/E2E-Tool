using System.Globalization;
using VDS.RDF;

namespace TTLtoRailModel.ElementsExtractorHelpers
{
    public static class  Extensions
    {
        public static bool? GetBoolValue(this INode? node)
        {
            if (node is not ILiteralNode literal)
                return null;

            return bool.TryParse(literal.Value, out var value)
                ? value
                : null;
        }

        public static double? GetDoubleValue(this INode? node)
        {
            if (node is not ILiteralNode literal)
                return null;

            return double.TryParse(
                literal.Value,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var value)
                ? value
                : null;
        }
    }
}
