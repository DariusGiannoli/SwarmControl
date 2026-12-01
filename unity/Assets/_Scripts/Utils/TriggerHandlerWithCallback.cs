using UnityEngine;
using UnityEngine.Events;
#if UNITY_EDITOR
using UnityEditor;
#endif
using System.Collections;

public class TriggerHandlerWithCallback : MonoBehaviour
{
    [TagSelector] // Custom attribute for tag selection
    public string targetTag; // Tag to filter the objects

    [SerializeField] private bool useUnityEvent = true;
    [SerializeField] private bool isStart = true;
    [SerializeField] private float postRunTailSeconds = 1f;
    public UnityEvent onTriggerEnter;

    private static Timer timer;

    public static void setGM(GameObject gameManager) => timer = gameManager.GetComponent<Timer>();

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(targetTag)) return;
        if (!useUnityEvent)
        {
            onTriggerEnter?.Invoke();
            return;
        }

        if (isStart)
        {
            timer.StartTimer();
            return;
        }

        // Several agents may enter the finish trigger during a single physics step.
        if (!timer.IsRunning) return;
        timer.StopTimer();
        if (Timer.isValidTime())
            StartCoroutine(ExportAfterPostRunTail());
        else
            swarmModel.restart();
    }

    private IEnumerator ExportAfterPostRunTail()
    {
        if (postRunTailSeconds > 0f)
            yield return new WaitForSeconds(postRunTailSeconds);
        saveInfoToJSON.exportData(false);
    }
}

public class TagSelectorAttribute : PropertyAttribute { }

#if UNITY_EDITOR
[CustomPropertyDrawer(typeof(TagSelectorAttribute))]
public class TagSelectorPropertyDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType == SerializedPropertyType.String)
        {
            EditorGUI.BeginProperty(position, label, property);
            property.stringValue = EditorGUI.TagField(position, label, property.stringValue);
            EditorGUI.EndProperty();
        }
        else
        {
            EditorGUI.PropertyField(position, property, label);
            Debug.LogWarning("TagSelector can only be used with string properties.");
        }
    }
}
#endif
