# State navigation

## Purpose

The State folder contains an abstract State class in the States namespace. It represents a linked sequence of states with forward navigation, replacement, back navigation, and a focus callback.

A concrete state derives from State and implements Focuse(), which is called when that state becomes the active end of the sequence.

## Define and navigate states

    using System;

    public sealed class HomeState : States.State
    {
        public override void Focuse()
        {
            Console.WriteLine("Home is active");
        }
    }

    public sealed class DetailsState : States.State
    {
        public override void Focuse()
        {
            Console.WriteLine("Details is active");
        }
    }

    var home = new HomeState();
    var details = new DetailsState();

    home.Focuse();
    home.Next(details); // links Details after Home and focuses Details
    details.Back();     // removes Details and focuses Home

## Navigation members

- Next(nextState): attach a following state and move focus to the last state in the resulting chain.
- Replace(replacementState): replace the current state in its chain and focus the last state after replacement.
- Back(): detach the current state from its predecessor and focus that predecessor.
- Route(): return the last state in the current forward chain.
- BackLock and NextLock: prevent the corresponding navigation operation when set to true.
- Focuse(): abstract method implemented by each concrete state to activate/render that state.

## Lifecycle considerations

- Call Next only after the current state has been established as the active state in your application.
- Back requires a predecessor; calling it on the first state has no valid previous state in the current implementation.
- Replace also assumes that the current state is linked to a predecessor.
- The class manages navigation links only. It does not create UI elements, persist navigation history, or automatically dispose resources owned by a state.
- Keep state activation and resource cleanup in the concrete Focuse implementation or in application-level lifecycle hooks.
