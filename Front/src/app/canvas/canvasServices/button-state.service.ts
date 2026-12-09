import { Injectable, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class ButtonStateService {
  segmentProfileActive = false;
  timingPointActive = false;

   /// Reactive Save and Undo states
  readonly canSave = signal(false);
  readonly canUndo = signal(false);

  // Enable Save when the model has changes
  markChanged(): void {
    this.canSave.set(true);
  }

  // Disable Save after successful saving
  markSaved(): void {
    this.canSave.set(false);
  }

  markUndoAvailable(): void {
    this.canUndo.set(true);
  }

  markUndoUnavailable(): void {
    this.canUndo.set(false);
  }
}
