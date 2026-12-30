// <copyright file="ScreenImageUnitTest.cs" company="Paul Mattes">
//     Copyright (c) Paul Mattes. All rights reserved.
// </copyright>

namespace Wx3270
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    /// Unit test for the <see cref="ScreenImage"/> class.
    /// </summary>
    [TestClass]
    public class ScreenImageUnitTest
    {
        /// <summary>
        /// Test the selection size when nothing is selected.
        /// </summary>
        [TestMethod]
        public void SelectionSizeNone()
        {
            var image = new ScreenImage();
            VerifyNoSelection(image);
        }

        /// <summary>
        /// Test the selection size for rectangular (3270-mode) selections.
        /// </summary>
        [TestMethod]
        public void SelectionSize3270()
        {
            var image = new ScreenImage();

            // One cell, in the corner.
            image.SetSelect3270(23, 79, 1, 1);
            VerifySelection(image, 1, 1, 1);

            // A region in the middle, which replaces the previous selection.
            image.SetSelect3270(2, 5, 10, 30);
            VerifySelection(image, 10, 30, 300);

            // The whole screen.
            image.SetSelect3270(0, 0, 24, 80);
            VerifySelection(image, 24, 80, 1920);
        }

        /// <summary>
        /// Test the selection size for continuous (NVT-mode) selections.
        /// </summary>
        [TestMethod]
        public void SelectionSizeNvt()
        {
            var image = new ScreenImage();
            image.Resize(3, 10, false);
            image.SelectState = SelectState.LastNvt;

            // Part of one row.
            image.Image[0, 0].Text = 'A';
            image.SetSelectNvt(0, 4);
            VerifySelection(image, 1, 5, 1);

            // From the end of one row to the next. Trailing blanks are removed, and the newline
            // gets a CR/LF before the first non-blank character on the next line.
            image.Image[1, 2].Text = 'B';
            image.SetSelectNvt(0, 12);
            VerifySelection(image, 2, 10, 6);
            Assert.AreEqual("A" + System.Environment.NewLine + "  B", image.GetSelectionText());

            // A selected blank line still contributes the newline emitted by the copy logic.
            image.Image[1, 2].Text = ' ';
            image.SetSelectNvt(0, 12);
            VerifySelection(image, 2, 10, 3);
            Assert.AreEqual("A" + System.Environment.NewLine, image.GetSelectionText());
        }

        /// <summary>
        /// Test that an NVT DBCS character counts as one copied character.
        /// </summary>
        [TestMethod]
        public void SelectionSizeNvtDbcs()
        {
            var image = new ScreenImage();
            image.Resize(1, 10, false);
            image.SelectState = SelectState.LastNvt;
            image.Image[0, 0].Text = 'X';
            image.Image[0, 0].GraphicRendition = GraphicRendition.Wide;
            image.Image[0, 1].Text = '\0';
            image.Image[0, 1].GraphicRendition = GraphicRendition.Wide;

            image.SetSelectNvt(0, 1);

            VerifySelection(image, 1, 2, 1);
        }

        /// <summary>
        /// Test the selection size after the selection is removed.
        /// </summary>
        [TestMethod]
        public void SelectionSizeUnselect()
        {
            var image = new ScreenImage();
            image.SetSelect3270(2, 5, 10, 30);
            image.UnselectAll();
            VerifyNoSelection(image);
        }

        /// <summary>
        /// Verify the size of a selection.
        /// </summary>
        /// <param name="image">Screen image.</param>
        /// <param name="expectedRows">Expected number of rows.</param>
        /// <param name="expectedColumns">Expected number of columns.</param>
        /// <param name="expectedCells">Expected number of cells.</param>
        private static void VerifySelection(ScreenImage image, int expectedRows, int expectedColumns, int expectedCells)
        {
            Assert.IsTrue(image.GetSelectionSize(out int rows, out int columns, out int cells));
            Assert.AreEqual(expectedRows, rows);
            Assert.AreEqual(expectedColumns, columns);
            Assert.AreEqual(expectedCells, cells);
        }

        /// <summary>
        /// Verify that nothing is selected.
        /// </summary>
        /// <param name="image">Screen image.</param>
        private static void VerifyNoSelection(ScreenImage image)
        {
            Assert.IsFalse(image.GetSelectionSize(out int rows, out int columns, out int cells));
            Assert.AreEqual(0, rows);
            Assert.AreEqual(0, columns);
            Assert.AreEqual(0, cells);
        }
    }
}
