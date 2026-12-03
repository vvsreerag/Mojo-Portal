using mojoPortal.Business.WebHelpers;
using System;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace mojoPortal.Web.Editor;

public class CKEditorAdapter : IWebEditor
{
	public CKEditorAdapter() => InitializeEditor();


	#region Private Properties

	private readonly CKEditorControl _editor = new();

	#endregion


	#region Public Properties

	public string ControlID
	{
		get => _editor.ID;
		set => _editor.ID = value;
	}

	public string ClientID => _editor.ClientID;

	public string Text
	{
		get => _editor.Text;
		set => _editor.Text = value;
	}

	public string ScriptBaseUrl { get; set; } = string.Empty;

	public string SiteRoot { get; set; } = string.Empty;

	public string SkinName { get; set; } = string.Empty;

	private string _editorCssUrl = string.Empty;
	public string EditorCSSUrl
	{
		get => _editorCssUrl;
		set
		{
			_editorCssUrl = value;
			_editor.EditorCSSUrl = value;
		}
	}

	private Unit _width = Unit.Percentage(98);
	public Unit Width
	{
		get => _width;
		set
		{
			_width = value;
			_editor.Width = value;
		}
	}

	private Unit _height = Unit.Pixel(350);
	public Unit Height
	{
		get => _height;
		set
		{
			_height = value;
			_editor.Height = value;
		}
	}

	private Direction _textDirection = Direction.LeftToRight;
	public Direction TextDirection
	{
		get => _textDirection;
		set
		{
			_textDirection = value;
			_editor.TextDirection = value;
		}
	}

	private ToolBar _toolBar = ToolBar.AnonymousUser;
	public ToolBar ToolBar
	{
		get => _toolBar;
		set
		{
			_toolBar = value;
			_editor.ToolBar = value;
			SetToolBar();
		}
	}

	private bool _setFocusOnStart;
	public bool SetFocusOnStart
	{
		get => _setFocusOnStart;
		set
		{
			_setFocusOnStart = value;
			_editor.AutoFocus = value;
		}
	}

	private bool _fullPageMode;
	public bool FullPageMode
	{
		get => _fullPageMode;
		set
		{
			_fullPageMode = value;
			_editor.FullPageMode = value;
		}
	}

	public bool UseFullyQualifiedUrlsForResources { get; set; } = false;

	#endregion


	#region Private Methods

	private void InitializeEditor() =>
		_editor.Skin = WebConfigSettings.CKEditorSkin;


	private void SetToolBar()
	{
		var siteSettings = CacheHelper.GetCurrentSiteSettings();
		var skinRootFolder = SiteUtils.GetSiteSkinFolderPath();
		var currentSkin = siteSettings.Skin;
		var currentPage = CacheHelper.GetCurrentPage();

		if (currentPage != null && !string.IsNullOrEmpty(currentPage.Skin))
		{
			currentSkin = currentPage.Skin;
		}

		var skinTemplates = new FileInfo($"""{skinRootFolder + currentSkin}\config\ckeditortemplates.js""");
		var skinUrl = SiteUtils.DetermineSkinBaseUrl(currentSkin);

		_editor.MojoSkinPath = skinUrl;

		switch (ToolBar)
		{
			case ToolBar.Full:
				_editor.FileManagerUrl = WebConfigSettings.FileDialogRelativeUrl.ToLinkBuilder().ToString();
				_editor.EnableFileBrowser = true;
				_editor.StylesJsonUrl = "~/Services/CKeditorStyles.ashx"
					.ToLinkBuilder()
					.AddParam("cb", Guid.NewGuid().ToString("N")) //cache busting guid
					.ToString();
				_editor.DropFileUploadUrl = $"~/api/FileUpload/UploadFromEditor"
					.ToLinkBuilder()
					.AddParam("rz", true)
					.AddParam("ko", WebConfigSettings.KeepFullSizeImagesDroppedInEditor.ToString().ToLower())
					.AddParam("t", Global.FileSystemToken)
					.ToString();

				break;

			case ToolBar.FullWithTemplates:
				_editor.FileManagerUrl = WebConfigSettings.FileDialogRelativeUrl.ToLinkBuilder().ToString();
				_editor.EnableFileBrowser = true;
				_editor.TemplatesJsonUrl = "~/Services/CKeditorTemplates.ashx"
					.ToLinkBuilder()
					.AddParam("cb", Guid.NewGuid().ToString("N")) //cache busting guid
					.ToString();

				if (skinTemplates.Exists)
				{
					_editor.SkinTemplatesUrl = $"~/{skinUrl}config/ckeditortemplates.js"
						.ToLinkBuilder()
						.AddParam("cb", Guid.NewGuid().ToString("N")) //cache busting guid
						.ToString();
				}

				_editor.StylesJsonUrl = "~/Services/CKeditorStyles.ashx"
					.ToLinkBuilder()
					.AddParam("cb", Guid.NewGuid().ToString("N")) //cache busting guid
					.ToString();
				_editor.DropFileUploadUrl = $"~/api/FileUpload/UploadFromEditor"
					.ToLinkBuilder()
					.AddParam("rz", true)
					.AddParam("ko", WebConfigSettings.KeepFullSizeImagesDroppedInEditor.ToString().ToLower())
					.AddParam("t", Global.FileSystemToken)
					.ToString();

				break;

			case ToolBar.Newsletter:
				_editor.FileManagerUrl = WebConfigSettings.FileDialogRelativeUrl.ToLinkBuilder().ToString();
				_editor.EnableFileBrowser = true;
				_editor.FullPageMode = true;

				break;

			case ToolBar.ForumWithImages:
				_editor.FileManagerUrl = WebConfigSettings.FileDialogRelativeUrl.ToLinkBuilder().ToString();
				_editor.EnableFileBrowser = true;
				_editor.ForcePasteAsPlainText = true;

				break;

			case ToolBar.Forum:
				_editor.ForcePasteAsPlainText = true;

				break;

			case ToolBar.AnonymousUser:

				break;

			case ToolBar.SimpleWithSource:

				break;
		}
	}

	#endregion


	#region Public Methods

	public Control GetEditorControl()
	{
		InitializeEditor();

		return _editor;
	}

	#endregion
}
