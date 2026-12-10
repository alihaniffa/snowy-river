using Godot;
using HorseValley.Core;

namespace HorseValley.Horse;

/// <summary>
/// Connects the plain C# HorseState to the Godot scene.
/// Prototype controls: hold Space to apply pressure, release Space to release it.
/// </summary>
public partial class HorseController : Node3D
{
    [Export] public float BaselineTension { get; set; } = 0.3f;
    [Export] public float Sensitivity { get; set; } = 1f;

    private HorseState _state = null!;
    private Label3D _label = null!;
    private string _lastResult = "Hold Space to apply pressure";

    public override void _Ready()
    {
        _state = new HorseState(new Temperament(BaselineTension, Sensitivity));
        _label = GetNode<Label3D>("StateLabel");
    }

    public override void _Process(double delta)
    {
        // "ui_accept" is mapped to Space and Enter by default.
        if (Input.IsActionJustPressed("ui_accept"))
        {
            _state.ApplyPressure();
        }

        if (Input.IsActionJustReleased("ui_accept"))
        {
            _lastResult = _state.ReleasePressure() switch
            {
                ReleaseQuality.Good => "Good release! Trust up.",
                ReleaseQuality.Late => "Too late. The horse got tense.",
                ReleaseQuality.Early => "Too early. Nothing learned.",
                ReleaseQuality.Tense => "Too late. The horse got tense.",
                _ => _lastResult
            };
        }

        _state.Tick((float)delta);

        string status = _state.IsGiving ? "Horse is giving! Release now"
            : _state.IsTrustDraining ? "Horse is tense! Trust is draining..."
            : _state.IsUnderPressure ? "Applying pressure..."
            : _state.IsTrustBlocked ? "Horse is too tense to learn trust."
            : "Resting";

        _label.Text = $"{status}\nTension {_state.Tension:P0}   Trust {_state.Trust:P0}\n{_lastResult}";
    }
}
