using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// This renders the items in the device combo
    /// </summary>
    //*******************************************************************************************************
    internal sealed class DeviceItemRenderer : Component
    {
        //===================================================================================================
        /// <summary>
        /// SHSTOCKICONID values from ShellAPI.h are stable across Windows versions.
        /// </summary>
        private enum StockIconId
        {
            RemovableDrive = 7,
            CellPhone = 99
        }

        //===================================================================================================
        /// <summary>
        /// Describes the native Shell icon handle, image indices and source path.
        /// </summary>
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct StockIconInfo
        {
            internal uint Size;
            internal IntPtr IconHandle;
            internal int SystemImageIndex;
            internal int IconIndex;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            internal string Path;
        }

        //===================================================================================================
        /// <summary>
        /// Requests a standard Windows icon for the selected device category.
        /// </summary>
        /// <param name="eId">Shell stock icon identifier.</param>
        /// <param name="uFlags">Requested icon size and retrieval options.</param>
        /// <param name="oInfo">Structure initialized with its size and filled by the Shell.</param>
        /// <returns>The HRESULT reported by the Shell.</returns>
        [DllImport("shell32.dll", ExactSpelling = true)]
        private static extern int SHGetStockIconInfo(
            StockIconId eId,
            uint uFlags,
            ref StockIconInfo oInfo);


        //===================================================================================================
        /// <summary>
        /// Releases a native icon handle after the managed copy has been created.
        /// </summary>
        /// <param name="hIcon">Owned icon handle returned by the Shell.</param>
        /// <returns>True if the icon was destroyed.</returns>
        [DllImport("user32.dll", ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        //===================================================================================================
        /// <summary>
        /// Cache one pair per form. Repainting and rescanning must not allocate native icons.
        /// </summary>
        private readonly Icon m_oPhone = LoadIcon(StockIconId.CellPhone);
        //===================================================================================================
        /// <summary>
        /// Cache one pair per form. Repainting and rescanning must not allocate native icons.
        /// </summary>
        private readonly Icon m_oDrive = LoadIcon(StockIconId.RemovableDrive);


        //===================================================================================================
        /// <summary>
        /// Copies a Windows Shell icon and releases the handle owned by the caller.
        /// </summary>
        /// <param name="eId">Standard Shell icon for the device category.</param>
        /// <returns>A managed copy or null to use the original vector drawing.</returns>
        //===================================================================================================
        private static Icon LoadIcon(
            StockIconId eId
            )
        {
            const uint c_uIcon = 0x100; // SHGSI_ICON with SHGSI_LARGEICON
            StockIconInfo oInfo = new StockIconInfo { Size = (uint)Marshal.SizeOf(typeof(StockIconInfo)) };

            try
            {
                // Request a native handle only for the lifetime of the managed icon copy.
                int nResult = SHGetStockIconInfo(eId, c_uIcon, ref oInfo);

                if (nResult < 0 || oInfo.IconHandle == IntPtr.Zero)
                    return null;

                // Clone the borrowed icon before the finally block releases the Shell handle.
                using (Icon oBorrowed = Icon.FromHandle(oInfo.IconHandle))
                    return (Icon)oBorrowed.Clone();
            }
            catch (EntryPointNotFoundException) { return null; }
            catch (DllNotFoundException) { return null; }
            catch (ArgumentException) { return null; }
            finally
            {
                if (oInfo.IconHandle != IntPtr.Zero)
                    DestroyIcon(oInfo.IconHandle);
            }
        }

        //===================================================================================================
        /// <summary>
        /// Release cached copies together with the other form components.
        /// </summary>
        /// <param name="bDisposing">True when the owning component container is disposed.</param>
        //===================================================================================================
        protected override void Dispose(bool bDisposing)
        {
            if (bDisposing)
            {
                m_oPhone?.Dispose();
                m_oDrive?.Dispose();
            }
            base.Dispose(bDisposing);
        }

        //===================================================================================================
        /// <summary>
        /// Draws a device entry with its icon on the leading edge of the text.
        /// </summary>
        /// <param name="oSender">Device selection combo box.</param>
        /// <param name="oEventArgs">Item index, drawing bounds, graphics context and selection state.</param>
        //===================================================================================================
        internal void DrawItem(
            object oSender,
            DrawItemEventArgs oEventArgs)
        {
            ComboBox ctlCombo = (ComboBox)oSender;

            oEventArgs.DrawBackground();

            // A paint request can arrive with no selected item
            // while the device list is being rebuilt.
            if (oEventArgs.Index >= 0 &&
                oEventArgs.Index < ctlCombo.Items.Count &&
                ctlCombo.Items[oEventArgs.Index] is ComboBoxItem item)
            {
                DrawContent(oEventArgs, item, ctlCombo.RightToLeft == RightToLeft.Yes);
            }

            oEventArgs.DrawFocusRectangle();
        }

        //===================================================================================================
        /// <summary>
        /// Positions the icon and device name according to the reading direction.
        /// </summary>
        /// <param name="oEventArgs">Drawing surface and bounds of the current list item.</param>
        /// <param name="oItem">Device whose name and icon should be rendered.</param>
        /// <param name="bRightToLeft">True to place the icon to the right of the text.</param>
        //===================================================================================================
        internal void DrawContent(
            DrawItemEventArgs oEventArgs, 
            ComboBoxItem oItem, 
            bool bRightToLeft)
        {
            Rectangle oBounds = oEventArgs.Bounds;

            // Scale the icon and its padding together when Windows changes the row height.
            int nGap = Math.Max(2, oBounds.Height / 8);

            int nSize = oBounds.Height - 2 * nGap;

            if (nSize <= 0 || oBounds.Width < oBounds.Height)
                return;

            Color color = (oEventArgs.State & DrawItemState.Disabled) != 0 
                ? SystemColors.GrayText : oEventArgs.ForeColor;

            // Mirror the icon position with the reading direction while keeping the same edge inset.
            int x = bRightToLeft ? 
                oBounds.Right - nGap - nSize : 
                oBounds.Left + nGap;

            Icon oIcon = oItem.Kind == DeviceKind.Portable ? m_oPhone : m_oDrive;

            if (oIcon != null)
            {
                Rectangle oIconBounds = new Rectangle(
                    x,
                    oBounds.Top + nGap,
                    nSize,
                    nSize);

                oEventArgs.Graphics.DrawIcon(oIcon, oIconBounds);
            }
            else
            {
                // Use the same bounds for the drawn symbol when the Shell has no suitable icon.
                DrawFallbackIcon(
                    oEventArgs.Graphics,
                    oItem.Kind,
                    color,
                    x,
                    oBounds.Top + nGap,
                    nSize);
            }

            TextFormatFlags eFlags = 
                TextFormatFlags.SingleLine | 
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | 
                TextFormatFlags.NoPrefix;

            // Reserve a square at the leading edge before asking Windows to truncate the label.
            oBounds.Width -= oBounds.Height;

            // Align the text with the leading edge and keep the icon area clear in both reading directions.
            if (bRightToLeft)
                eFlags |= TextFormatFlags.RightToLeft | TextFormatFlags.Right;
            else
                oBounds.X += oBounds.Height;

            TextRenderer.DrawText(
                oEventArgs.Graphics, 
                oItem.m_strName, 
                oEventArgs.Font, 
                oBounds, 
                color,
                eFlags);
        }

        //===================================================================================================
        /// <summary>
        /// Draws a device symbol when the corresponding Shell icon is unavailable.
        /// </summary>
        /// <param name="oGraphics">Drawing surface of the combo box item.</param>
        /// <param name="eKind">Source category that determines the symbol shape.</param>
        /// <param name="oColor">Foreground color for the symbol.</param>
        /// <param name="x">Left edge of the icon in pixels.</param>
        /// <param name="y">Top edge of the icon in pixels.</param>
        /// <param name="nSize">Width and height of the square icon in pixels.</param>
        //===================================================================================================
        private static void DrawFallbackIcon(
            Graphics oGraphics, 
            DeviceKind eKind, 
            Color oColor, 
            int x, 
            int y, 
            int nSize
            )
        {
            // Save the state of the graphics, because we apply transforms
            GraphicsState oState = oGraphics.Save();

            try
            {
                // Both outlines use a 24 by 24 coordinate grid with its origin
                // at the icon's top left.
                oGraphics.TranslateTransform(x, y);
                oGraphics.ScaleTransform(nSize / 24f, nSize / 24f);

                oGraphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (Pen open = new Pen(oColor, 2) 
                        { 
                            LineJoin = LineJoin.Round 
                        }
                      )
                {
                    using (var brush = new SolidBrush(oColor))
                    {
                        if (eKind == DeviceKind.Portable)
                        {
                            oGraphics.DrawRectangle(open, 5, 1, 14, 22);
                            oGraphics.DrawLine(open, 9, 4, 15, 4);
                            oGraphics.FillEllipse(brush, 10.5f, 18, 3, 3);
                        }
                        else
                        {
                            // The sloping edges meet the drive's front panel
                            // at the same height as the horizontal divider.
                            oGraphics.DrawPolygon(open, new[] {
                            new Point(1, 13), new Point(5, 4), new Point(19, 4),
                            new Point(23, 13), new Point(23, 20), new Point(1, 20)
                        });
                            oGraphics.DrawLine(open, 1, 13, 23, 13);
                            oGraphics.FillEllipse(brush, 17, 15, 3, 3);
                        }
                    }
                }
            }
            finally 
            { 
                // The event also uses this graphics context for the label and focus rectangle.
                oGraphics.Restore(oState); 
            }
        }
    }
}
