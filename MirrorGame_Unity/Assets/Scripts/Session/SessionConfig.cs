using System;

[Serializable]
public class SessionConfig
{
    public string PatientId;
    public string PatientName;

    public string SelectedExercise = "ColorSort";
    public bool affectedLeftSide = true;
    public bool robotEnabled = false;
    public int sessionDurationMin = 10;
    public string TherapyMode = "VisualOnly";
    public int TotalObjects = 8;
    public int Difficulty = 1;

    // Calibración (llenada en 02_session_calibration)
    public float calMinX = -0.4f;
    public float calMaxX = 0.4f;
    public float calMinY = -0.3f;
    public float calMaxY = 0.4f;
    public float calMinZ = 0.25f;
    public float calMaxZ = 0.8f;
    public bool calibrationCompleted = false;
}