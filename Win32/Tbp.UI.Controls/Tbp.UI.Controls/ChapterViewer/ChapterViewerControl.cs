using Adaptive.Intelligence.Shared.UI;
using System.ComponentModel;
using Tbp.Model;

namespace Tbp.UI.Controls.ChapterViewer
{
    /// <summary>
    /// Provides a UI control for viewing the content of a chapter of a book of the Bible.
    /// </summary>
    /// <seealso cref="AdaptiveControlBase" />
    public partial class ChapterViewerControl : AdaptiveControlBase
    {
        #region Private Member Declarations
        /// <summary>
        /// The reference to the book containing the chapter.
        /// </summary>
        private Book? _book;

        /// <summary>
        /// The current chapter to be displayed.
        /// </summary>
        private Chapter? _current;

        /// <summary>
        /// The chapters list reference.
        /// </summary>
        private ChapterCollection? _chapters;

        /// <summary>
        /// The current translation selection.
        /// </summary>
        private Translation? _translation;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="ChapterViewerControl"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public ChapterViewerControl()
        {
            InitializeComponent();
        }

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (!IsDisposed && disposing)
            {
                components?.Dispose();
            }

            _chapters = null;
            components = null;
            _book = null;
            _current = null;
            _translation = null;
            base.Dispose(disposing);
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets or sets the reference the book instance containing the chapter.
        /// </summary>
        /// <value>
        /// The <see cref="Book"/> instance.
        /// </value>
        [Browsable(false),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Book? Book
        {
            get => _book;
            set
            {
                _book = value;
                _chapters = _book?.Chapters;

                if (_book != null && _chapters != null)
                {
                    BookLabel.Text = _book.Name;
                    _current = _chapters[0];
                    if (_current != null)
                        ChapterLabel.Text = "Chapter " + _current.ToString();
                    SetText();
                }
            }
        }

        /// <summary>
        /// Gets the reference to the current chapter being viewed.
        /// </summary>
        /// <value>
        /// The current <see cref="Chapter"/> instance.
        /// </value>
        [Browsable(false),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Chapter? CurrentChapter
        {
            get
            {
                return _current;
            }
        }

        /// <summary>
        /// Gets or sets the reference to the translation to use.
        /// </summary>
        /// <value>
        /// The <see cref="Translation"/> instance, or <b>null</b>.
        /// </value>
        [Browsable(false),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Translation? Translation
        {
            get
            {
                return _translation;
            }
            set
            {
                if (_translation == null)
                {
                    _chapters?.Clear();
                    _chapters = null;
                    _current = null;
                }
                _translation = value;
                Invalidate();
            }
        }

        #endregion

        #region Protected Method Overrides
        /// <summary>
        /// Assigns the event handlers for the controls on the dialog.
        /// </summary>
        /// <remarks>
        /// It is recommended that the overrides of this method call the base method.
        /// </remarks>
        protected override void AssignEventHandlers()
        {

        }

        /// <summary>
        /// Removes the event handlers for the controls on the dialog.
        /// </summary>
        /// <remarks>
        /// It is recommended that the overrides of this method call the base method.
        /// </remarks>
        protected override void RemoveEventHandlers()
        {

        }
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// Sets the content of he control to the specified chapter.
        /// </summary>
        /// <param name="chapter">
        /// The <see cref="Chapter"/> to be displayed, or <b>null</b>/
        /// </param>
        public void SetChapter(Book? book, Chapter? chapter)
        {
            _current = chapter;
            _book = book;
            _chapters = _book?.Chapters;

            if (_book != null && _chapters != null)
            {
                if (_current != null)
                {
                    _current.LoadVerses(_translation?.Id ?? 0);
                    ChapterLabel.Text = _current!.ToString();
                    SetText();
                }
                else
                {
                    ChapterLabel.Text = string.Empty;
                    ContentText.Text = string.Empty;
                }
            }
        }
        #endregion

        #region Private Methods / Functions
        /// <summary>
        /// Sets the text to be displayed.
        /// </summary>
        private void SetText()
        {
            if (_current != null && _translation != null)
                ContentText.Text = _current.ConcatenateVersesForDisplay();
        }
        #endregion
    }
}
