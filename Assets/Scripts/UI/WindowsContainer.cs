using System;
using System.Collections.Generic;
using PTP.Core;
using UnityEngine;

namespace PTP.UI
{
    public sealed class WindowsContainer : MonoBehaviour
    {
        private const bool INCLUDE_INACTIVE_WINDOWS = true;
        private readonly Dictionary<Type, IWindow> _windows = new();

        public IWindow GetWindow<TWindow>() where TWindow : IWindow
        {
            var type = typeof(TWindow);
            if (_windows.TryGetValue(type, out var window))
            {
                return window;
            }

            _windows[type] = window = GetComponentInChildren<TWindow>(INCLUDE_INACTIVE_WINDOWS);
            return window;
        }
    }
}