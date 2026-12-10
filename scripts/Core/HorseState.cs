using System;

namespace HorseValley.Core;

/// <summary>How well a release of pressure was timed.</summary>
public enum ReleaseQuality
{
	None,
	Early, // released before the horse gave: nothing learned
	Good,  // released just after the horse gave: trust up, Tension down
	Late,   // kept pushing after the horse gave: trust down, Tension up
	Tense // kept pushing after the horse gave, and the horse was too tense to learn: Tension down
}

/// <summary>Inherited personality values. Later these come from genetics.</summary>
public sealed record Temperament(
	float BaselineTension = 0.3f, // how tense the horse is when left alone (0 to 1)
	float Sensitivity = 1f,       // how quickly pressure winds the horse up
	float TrustGainRate = 1f);    // how quickly good handling builds trust

/// <summary>
/// The horse's hidden internal state. Plain C# with no Godot code,
/// so it can be unit tested on its own.
/// </summary>
public sealed class HorseState
{
	// Tuning values: change these to change how the horse feels to work with.
	private const float PressureTensionRate = 0.15f; // Tension gained per second under pressure
	private const float CalmRate = 0.05f;            // Tension lost per second at rest
	private const float ReleaseWindow = 0.6f;        // seconds after the horse gives to release
	private const float MinGiveTime = 0.8f;          // earliest the horse can give
	private const float MaxGiveTime = 2.5f;          // latest the horse can give
	private const float LearningThreshold = 0.6f;   // Tension above which the horse can't trust
	private const float TrustDrainThreshold = 0.8f;    // Tension above which the horse loses trust
	private const float TrustDrainRate = 0.1f;     // Trust lost per second above the threshold

	private readonly Temperament _temperament;
	private readonly Random _random;
	private bool _underPressure;
	private float _pressureTime;
	private float _giveTime;

	public float Tension { get; private set; }
	public float Trust { get; private set; }
	public float Energy { get; private set; } = 1f;

	public bool IsUnderPressure => _underPressure;
	public bool IsTrustDraining => Tension > TrustDrainThreshold; // true if the horse is too tense and losing trust over time
	public bool IsTrustBlocked => Tension >= LearningThreshold; // true if the horse is too tense to learn trust

	/// <summary>True once the horse has softened or yielded to the pressure.</summary>
	public bool IsGiving => _underPressure && _pressureTime >= _giveTime;

	public HorseState(Temperament temperament, float startingTrust = 0.2f, int? seed = null)
	{
		_temperament = temperament;
		_random = seed.HasValue ? new Random(seed.Value) : new Random();
		Tension = Clamp01(temperament.BaselineTension);
		Trust = Clamp01(startingTrust);
	}

	public void ApplyPressure()
	{
		if (_underPressure) return;

		_underPressure = true;
		_pressureTime = 0f;

		// More trusting horses tend to give sooner.
		float range = (MaxGiveTime - MinGiveTime) * (1f - Trust * 0.5f);
		_giveTime = MinGiveTime + (float)_random.NextDouble() * range;
	}

	public ReleaseQuality ReleasePressure()
	{
		if (!_underPressure) return ReleaseQuality.None;
		_underPressure = false;

		ReleaseQuality quality;
		if (_pressureTime < _giveTime) quality = ReleaseQuality.Early;
		else if (_pressureTime <= _giveTime + ReleaseWindow) 
			quality = Tension < LearningThreshold ? ReleaseQuality.Good : ReleaseQuality.Tense;
		else quality = ReleaseQuality.Late;

		switch (quality)
		{
			case ReleaseQuality.Good:
				Trust = Clamp01(Trust + 0.05f * _temperament.TrustGainRate);
				Tension = Clamp01(Tension - 0.1f);
				break;
			case ReleaseQuality.Late:
				Trust = Clamp01(Trust - 0.03f);
				Tension = Clamp01(Tension + 0.1f * _temperament.Sensitivity);
				break;
			case ReleaseQuality.Tense:
				Tension = Clamp01(Tension - 0.1f);
				break;
			// Early: the horse learns nothing, but there is no penalty.
		}

		return quality;
	}

	/// <summary>Advance the simulation. Call once per frame.</summary>
	public void Tick(float delta)
	{
		if (_underPressure)
		{
			_pressureTime += delta;
			float rate = PressureTensionRate * _temperament.Sensitivity;

			// Still pushing after the horse gave: it winds up much faster.
			if (_pressureTime > _giveTime + ReleaseWindow) rate *= 3f;

			Tension = Clamp01(Tension + rate * delta);
			Energy = Clamp01(Energy - 0.01f * delta);
		}
		else
		{
			Tension = MoveToward(Tension, _temperament.BaselineTension, CalmRate * delta);
		}

		if (Tension > TrustDrainThreshold) // if the horse is too tense, it loses trust over time
		{
			Trust = Clamp01(Trust - TrustDrainRate * delta);
		}
	}

	private static float Clamp01(float value) => Math.Clamp(value, 0f, 1f); // it will limit the value to be between 0 and 1. If the value is less than 0, it will return 0. If the value is greater than 1, it will return 1. Otherwise, it will return the value itself.

	private static float MoveToward(float from, float to, float step) =>
		from < to ? Math.Min(from + step, to) : Math.Max(from - step, to);
}
