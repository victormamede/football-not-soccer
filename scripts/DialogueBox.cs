using Godot;

namespace Scripts;

/// <summary>
/// A simple text-box UI that shows one line at a time. ui_accept advances
/// through the lines; when the last line is dismissed (or ESC is pressed)
/// the box hides and the Closed signal fires. While open, IsOpen is true
/// so the OverworldPlayer can suppress movement.
/// </summary>
public partial class DialogueBox : CanvasLayer
{
	/// <summary>Fires after the box has finished closing (via Advance or ESC).</summary>
	[Signal] public delegate void ClosedEventHandler();

	[Export] private Control _root;
	[Export] private Label _speakerLabel;
	[Export] private Label _textLabel;

	public bool IsOpen => _root != null && _root.Visible;

	private string[] _lines = System.Array.Empty<string>();
	private int _index = 0;
	private string _speaker = "";

	public override void _Ready()
	{
		if (_root != null)
			_root.Visible = false;
	}

	/// <summary>Open the dialogue box and show the first line.</summary>
	public void Show(string speaker, string[] lines)
	{
		if (lines == null || lines.Length == 0) return;

		_speaker = speaker ?? "";
		_lines = lines;
		_index = 0;
		_root.Visible = true;
		UpdateLabels();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!IsOpen) return;

		if (@event.IsActionPressed("ui_accept"))
		{
			Advance();
			GetViewport().SetInputAsHandled();
		}
		else if (@event.IsActionPressed("ui_cancel"))
		{
			// ESC while talking closes the dialogue rather than bubbling up
			// to the overworld's "return to menu" handler.
			Close();
			GetViewport().SetInputAsHandled();
		}
	}

	private void Advance()
	{
		_index++;
		if (_index >= _lines.Length)
		{
			Close();
			return;
		}
		UpdateLabels();
	}

	private void UpdateLabels()
	{
		if (_speakerLabel != null)
		{
			_speakerLabel.Text = _speaker;
			_speakerLabel.Visible = !string.IsNullOrEmpty(_speaker);
		}
		if (_textLabel != null)
			_textLabel.Text = _lines[_index];
	}

	private void Close()
	{
		_root.Visible = false;
		_lines = System.Array.Empty<string>();
		_index = 0;
		EmitSignal(SignalName.Closed);
	}
}
