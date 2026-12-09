
import { Injectable } from '@angular/core';
import { ButtonStateService } from './button-state.service';

interface UndoAction {
  description: string;
  undo: () => Promise<void> | void;
}

@Injectable({
  providedIn: 'root'
})
export class UndoService {
  private history: UndoAction[] = [];

  constructor(private buttonState: ButtonStateService) {}

  push(action: UndoAction): void {
    this.history.push(action);

    console.log('UNDO ACTION ADDED:', action.description);
    console.log('UNDO HISTORY LENGTH:', this.history.length);

    this.buttonState.markUndoAvailable();
    this.buttonState.markChanged();

    console.log('CAN UNDO:', this.buttonState.canUndo());
    console.log('CAN SAVE:', this.buttonState.canSave());
  }

  async undo(): Promise<void> {
    const action = this.history[this.history.length - 1];

    if (!action) {
      return;
    }

    // Keep the action in history if undo fails.
    await action.undo();

    this.history.pop();

     // Undo changes the model, so Save must remain enabled.
    this.buttonState.markChanged();


    if (this.history.length === 0) {
      this.buttonState.markUndoUnavailable();
    }
  }
}
