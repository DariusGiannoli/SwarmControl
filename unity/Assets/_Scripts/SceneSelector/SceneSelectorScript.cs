using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSelectorScript : MonoBehaviour
{
    public enum Course { Practice, Course1, Course2 }
    public enum ControlInterface { BodyMotion, Transmitter }

    [SerializeField] private Course startingCourse = Course.Practice;
    [SerializeField] private ControlInterface controlInterface = ControlInterface.BodyMotion;

    // Existing log readers use these fields for session metadata.
    public static readonly string pid = "local";
    public static readonly bool _order = false;
    public static readonly bool _haptics = false;
    public static int experimentNumber => (int)currentCourse;

    private static readonly string[] CourseScenes = { "Practice", "Course1", "Course2" };
    private static SceneSelectorScript instance;
    private static Course currentCourse;
    private bool isLoading;

    public static bool UsesBodyMotion =>
        instance == null || instance.controlInterface == ControlInterface.BodyMotion;

    public static string getNameScene() => CourseScenes[(int)currentCourse];

    private void Awake()
    {
        instance = this;
        currentCourse = startingCourse;
    }

    private void Start() => StartCoroutine(LoadCourse(startingCourse));

    private IEnumerator LoadCourse(Course course)
    {
        isLoading = true;
        // Flush the outgoing recorder while it still knows the outgoing course.
        Scene setup = SceneManager.GetSceneByName("Setup");
        if (setup.isLoaded)
            yield return SceneManager.UnloadSceneAsync(setup);

        Scene previous = SceneManager.GetSceneByName(getNameScene());
        if (previous.isLoaded)
            yield return SceneManager.UnloadSceneAsync(previous);

        currentCourse = course;
        yield return SceneManager.LoadSceneAsync(getNameScene(), LoadSceneMode.Additive);
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(getNameScene()));
        yield return SceneManager.LoadSceneAsync("Setup", LoadSceneMode.Additive);
        isLoading = false;
    }

    public static void reset()
    {
        if (instance != null && !instance.isLoading)
            instance.StartCoroutine(instance.LoadCourse(currentCourse));
    }

    public static void nextScene()
    {
        if (instance == null || instance.isLoading) return;
        if (currentCourse == Course.Course2)
        {
            Debug.Log("Course 2 complete.");
            return;
        }
        instance.StartCoroutine(instance.LoadCourse((Course)((int)currentCourse + 1)));
    }
}
