using System;

namespace HaulHop.Menu
{
    /// <summary>A screen the main menu opens over itself and gets back from (settings, credits).</summary>
    internal interface IMenuPanel
    {
        bool IsOpen { get; }

        /// <summary>Raised after the panel closed itself or was closed by Back.</summary>
        event Action Closed;

        void Open();

        void Close();
    }
}
