using System.IO;
using UnityEngine;

public class SessionDataLoader : MonoBehaviour
{
    public SesionData sesionCargada;

    public SesionData CargarUltimaSesion(string idPaciente)
    {
        string carpeta = Application.persistentDataPath;
        string[] archivos = Directory.GetFiles(carpeta, $"sesion_{idPaciente}_*.json");

        if (archivos.Length == 0)
        {
            Debug.LogWarning("No se encontraron sesiones para este paciente.");
            return null;
        }

        // Ordena por fecha de modificación, toma la más reciente
        System.Array.Sort(archivos, (a, b) => File.GetLastWriteTime(b).CompareTo(File.GetLastWriteTime(a)));

        string json = File.ReadAllText(archivos[0]);
        sesionCargada = JsonUtility.FromJson<SesionData>(json);
        return sesionCargada;
    }

    public SesionData[] CargarHistorialCompleto(string idPaciente)
    {
        string carpeta = Application.persistentDataPath;
        string[] archivos = Directory.GetFiles(carpeta, $"sesion_{idPaciente}_*.json");
        System.Array.Sort(archivos, (a, b) => File.GetLastWriteTime(a).CompareTo(File.GetLastWriteTime(b)));

        SesionData[] historial = new SesionData[archivos.Length];
        for (int i = 0; i < archivos.Length; i++)
        {
            historial[i] = JsonUtility.FromJson<SesionData>(File.ReadAllText(archivos[i]));
        }
        return historial;
    }
}