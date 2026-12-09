import { Component } from '@angular/core';
import { ButtonStateService } from '../../canvas/canvasServices/button-state.service';
import { UndoService } from '../../canvas/canvasServices/undo.service';
import { exportData } from '../../api/end_points';

@Component({
  selector: 'app-navbar-actions',
  imports: [],
  templateUrl: './navbar-actions.html',
  styleUrl: './navbar-actions.css',
})
export class NavbarActions {
  constructor(
    public state: ButtonStateService,
    private undoService: UndoService) {}

    async onSave(): Promise<void> {
    try {
      await exportData();

      this.state.markSaved();

      console.log('Model exported successfully.');
    } catch (error) {
      console.error('Save failed:', error);
    }
  }


  async onUndo(): Promise<void> {
    try {
      await this.undoService.undo();
    } catch (error) {
      console.error('Undo failed:', error);
    }
  }

  onRedo(): void {
    console.log('Redo clicked');
  }

  onSettings(): void {
    console.log('Settings clicked');
  }

  onInfo(): void {
    console.log('Info clicked');
  }

}
