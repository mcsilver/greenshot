/*
 * Greenshot - a free and open source screenshot tool
 * Copyright (C) 2007-2026 Thomas Braun, Jens Klingen, Robin Krom, Francis Noel
 * 
 * For more information see: https://getgreenshot.org/
 * The Greenshot project is hosted on GitHub https://github.com/greenshot/greenshot
 * 
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 * 
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 * 
 * You should have received a copy of the GNU General Public License
 * along with this program.  If not, see <https://www.gnu.org/licenses/>.
 */


using System.Windows;
using System.Windows.Controls.Primitives;
using Greenshot.Editor.Panels.ViewModels;

namespace Greenshot.Editor.Panels.Views
{
    /// <summary>
    /// The torn sides and the shadow of the selected torn edges
    /// </summary>
    public partial class TornEdgesSectionView
    {
        public TornEdgesSectionView()
        {
            InitializeComponent();
        }

        private void NewEdges_Click(object sender, RoutedEventArgs e) => (DataContext as TornEdgesSectionViewModel)?.NewEdges();
    }

    /// <summary>
    /// The aggregate selection reports a mixed state but toggles directly to all or none.
    /// </summary>
    public sealed class AllEdgesToggleButton : ToggleButton
    {
        protected override void OnToggle() => SetCurrentValue(IsCheckedProperty, IsChecked != true);
    }
}
