using UnityEngine;

public class GoalBox : MonoBehaviour
{
    public SortableObject.ColorType acceptedColor;
    public ColorSortExerciseManager manager; // se asigna UNA vez en el Inspector

    private void OnTriggerEnter(Collider other)
    {
        SortableObject sortable = other.GetComponent<SortableObject>();
        if (sortable == null) return;

        if (manager == null)
        {
            Debug.LogWarning("GoalBox: falta asignar 'manager' en el Inspector.", this);
            return;
        }

        if (sortable.colorType == acceptedColor)
            manager.RegisterCorrect(sortable, this);
        else
            manager.RegisterWrong(sortable, this);
    }
}