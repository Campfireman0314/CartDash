using System;
using Godot;

namespace CartDash.Audio;

[GlobalClass]
public partial class AudioEmitter3D : Node3D
{
    [Export] public AudioProfile Profile { get; set; }
    [Export] public NodePath ServicePath { get; set; }
    [Export] public bool AutoActivate { get; set; } = true;
    [Export] public bool AutoAcquireBank { get; set; } = true;

    [Export(PropertyHint.Range, "0.0,1.0,0.01")]
    public float Audibility { get; set; } = 1.0f;

    [Export(PropertyHint.Range, "1.0,100.0,0.5,suffix:m")]
    public float TeleportDistance { get; set; } = 15.0f;

    [Export(PropertyHint.Range, "0.0,30.0,0.1")]
    public float VelocityResponse { get; set; } = 10.0f;

    private AudioService _service;
    private AudioSourceId _sourceId;
    private AudioBankId _bankId;
    private Vector3 _previousPosition;
    private Vector3 _acousticVelocity;
    private double _updateAccumulator;
    private bool _hasPreviousPosition;
    private bool _bankAcquired;

    public AudioSourceId SourceId => _sourceId;
    public bool IsRegistered => _sourceId.IsValid;

    public override void _Ready()
    {
        CallDeferred(MethodName.ConnectToService);
    }

    public override void _Process(double delta)
    {
        if (!IsRegistered || Profile == null)
            return;

        _updateAccumulator += Math.Max(0.0, delta);
        if (_updateAccumulator < Profile.UpdateIntervalSeconds)
            return;

        double elapsed = _updateAccumulator;
        _updateAccumulator = 0.0;
        Vector3 position = GlobalPosition;
        if (!_hasPreviousPosition || position.DistanceTo(_previousPosition) >= TeleportDistance || elapsed <= 0.0)
        {
            _acousticVelocity = Vector3.Zero;
            _hasPreviousPosition = true;
        }
        else
        {
            Vector3 measuredVelocity = (position - _previousPosition) / (float)elapsed;
            float blend = Mathf.Clamp(VelocityResponse * (float)elapsed, 0.0f, 1.0f);
            _acousticVelocity = _acousticVelocity.Lerp(measuredVelocity, blend);
        }
        _previousPosition = position;

        _service.World.SetSpatialAttributes(_sourceId, new AudioSpatialAttributes(GlobalTransform, _acousticVelocity));
        _service.World.SetSourceAudibility(_sourceId, Audibility);
    }

    public override void _ExitTree()
    {
        if (_service?.World == null)
            return;

        if (_sourceId.IsValid)
            _service.World.UnregisterSource(_sourceId);
        if (_bankAcquired)
            _service.World.ReleaseBank(_bankId);
        _sourceId = default;
        _bankAcquired = false;
    }

    public bool SetActive(bool active)
    {
        if (!IsRegistered)
            return false;
        return active
            ? _service.World.ActivateSource(_sourceId)
            : _service.World.DeactivateSource(_sourceId);
    }

    public bool SetParameter(string parameterId, float normalizedValue)
    {
        return IsRegistered
            && !string.IsNullOrWhiteSpace(parameterId)
            && _service.World.SetParameter(_sourceId, new AudioParameterId(parameterId), normalizedValue);
    }

    private void ConnectToService()
    {
        if (Profile == null)
        {
            GD.PushError($"AUDIO_EMITTER_PROFILE_MISSING node={GetPath()}");
            return;
        }

        var errors = Profile.ValidateProfile();
        if (errors.Count > 0)
        {
            GD.PushError($"AUDIO_EMITTER_PROFILE_INVALID node={GetPath()} errors={string.Join(" ", errors)}");
            return;
        }

        _service = ResolveService();
        if (_service?.World == null)
        {
            GD.PushError($"AUDIO_EMITTER_SERVICE_MISSING node={GetPath()}");
            return;
        }

        _bankId = new AudioBankId(Profile.BankId);
        if (AutoAcquireBank)
        {
            _bankAcquired = _service.World.AcquireBank(_bankId);
            if (!_bankAcquired)
            {
                GD.PushError($"AUDIO_EMITTER_BANK_FAILED node={GetPath()} bank={_bankId}");
                return;
            }
        }

        if (_service.Catalog != null
            && !_service.Catalog.TryGetProfile(new AudioCueId(Profile.CueId), out _))
        {
            if (_bankAcquired)
                _service.World.ReleaseBank(_bankId);
            _bankAcquired = false;
            GD.PushError($"AUDIO_EMITTER_CUE_MISSING node={GetPath()} cue={Profile.CueId}");
            return;
        }

        try
        {
            _sourceId = _service.Catalog != null
                ? _service.World.RegisterSource(new AudioCueId(Profile.CueId))
                : _service.World.RegisterSource(Profile.BuildRegistration());
        }
        catch (Exception exception)
        {
            if (_bankAcquired)
                _service.World.ReleaseBank(_bankId);
            _bankAcquired = false;
            GD.PushError($"AUDIO_EMITTER_REGISTER_FAILED node={GetPath()} error={exception.Message}");
            return;
        }
        _service.World.SetSpatialAttributes(_sourceId, AudioSpatialAttributes.At(GlobalTransform));
        _service.World.SetSourceAudibility(_sourceId, Audibility);
        _previousPosition = GlobalPosition;
        _hasPreviousPosition = true;
        if (AutoActivate)
            _service.World.ActivateSource(_sourceId);
    }

    private AudioService ResolveService()
    {
        if (ServicePath != null && !ServicePath.IsEmpty)
            return GetNodeOrNull<AudioService>(ServicePath);
        return AudioService.Find(this);
    }
}
