using System;
using GTA;
using GTA.Native;

public class FerioHardStart : Script
{
    private readonly int _ferioHash;
    private int _vehHandle = 0;
    private bool _wasRunning = false;
    private int _stage = 0; // 0 = idle/ready, 1 = crank #1, 2 = sputter pause, 3 = crank #2 + flare
    private int _stageStartMs = 0;
    private int _cooldownUntilMs = 0;

    private static int Joaat(string key)
    {
        uint hash = 0;
        string lower = key.ToLowerInvariant();
        for (int i = 0; i < lower.Length; i++)
        {
            hash += lower[i];
            hash += (hash << 10);
            hash ^= (hash >> 6);
        }
        hash += (hash << 3);
        hash ^= (hash >> 11);
        hash += (hash << 15);
        return unchecked((int)hash);
    }

    public FerioHardStart()
    {
        _ferioHash = Joaat("ferio");
        Interval = 20;
        Tick += OnTick;
    }

    private void ResetState()
    {
        _stage = 0;
        _stageStartMs = 0;
    }

    private void OnTick(object sender, EventArgs e)
    {
        int ped = Function.Call<int>(Hash.PLAYER_PED_ID);
        if (ped == 0 || !Function.Call<bool>(Hash.IS_PED_IN_ANY_VEHICLE, ped, false))
        {
            _vehHandle = 0;
            _wasRunning = false;
            ResetState();
            return;
        }

        int vehHandle = Function.Call<int>(Hash.GET_VEHICLE_PED_IS_IN, ped, false);
        if (vehHandle == 0 || !Function.Call<bool>(Hash.DOES_ENTITY_EXIST, vehHandle))
        {
            _vehHandle = 0;
            _wasRunning = false;
            ResetState();
            return;
        }

        if (Function.Call<int>(Hash.GET_PED_IN_VEHICLE_SEAT, vehHandle, -1) != ped ||
            Function.Call<int>(Hash.GET_ENTITY_MODEL, vehHandle) != _ferioHash)
        {
            _vehHandle = 0;
            _wasRunning = false;
            ResetState();
            return;
        }

        bool isRunning = Function.Call<bool>(Hash.GET_IS_VEHICLE_ENGINE_RUNNING, vehHandle);
        int nowMs = Game.GameTime;

        if (_vehHandle != vehHandle)
        {
            _vehHandle = vehHandle;
            _wasRunning = isRunning;
            ResetState();
            return;
        }

        // Trigger 2-stage hard crank when Ferio transitions from engine-off to starting
        if (_stage == 0)
        {
            if (!_wasRunning && isRunning && nowMs >= _cooldownUntilMs)
            {
                _stage = 1;
                _stageStartMs = nowMs;
            }
            else if (!isRunning && nowMs >= _cooldownUntilMs)
            {
                float accel = Function.Call<float>(Hash.GET_CONTROL_NORMAL, 0, (int)Control.VehicleAccelerate);
                if (accel > 0.15f)
                {
                    Function.Call(Hash.SET_VEHICLE_ENGINE_ON, vehHandle, true, false, false);
                    _stage = 1;
                    _stageStartMs = nowMs;
                }
            }
        }
        else if (_stage == 1)
        {
            // Crank attempt #1 (750 ms heavy starter crank) -> sputter cut-out
            if (nowMs - _stageStartMs >= 750)
            {
                Function.Call(Hash.SET_VEHICLE_ENGINE_ON, vehHandle, false, true, true);
                _stage = 2;
                _stageStartMs = nowMs;
            }
        }
        else if (_stage == 2)
        {
            // Short sputter pause (180 ms), then crank attempt #2
            if (nowMs - _stageStartMs >= 180)
            {
                Function.Call(Hash.SET_VEHICLE_ENGINE_ON, vehHandle, true, false, false);
                _stage = 3;
                _stageStartMs = nowMs;
            }
        }
        else if (_stage == 3)
        {
            // Once second crank catches, give a crisp B16A startup rev flare (~0.62)
            if (isRunning && nowMs - _stageStartMs >= 420)
            {
                Vehicle veh = Game.Player.Character.CurrentVehicle;
                if (veh != null && veh.Exists())
                {
                    veh.CurrentRPM = 0.62f;
                }
                _cooldownUntilMs = nowMs + 2500;
                _stage = 0;
            }
            else if (nowMs - _stageStartMs >= 1800)
            {
                _cooldownUntilMs = nowMs + 2500;
                _stage = 0;
            }
        }

        _wasRunning = Function.Call<bool>(Hash.GET_IS_VEHICLE_ENGINE_RUNNING, vehHandle);
    }
}
