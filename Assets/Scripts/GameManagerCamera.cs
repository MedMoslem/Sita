using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerCamera : MonoBehaviour
{
    [Header("Camera")]
    public Camera mainCamera;

    [Header("Computer View")]
    public Transform computerViewPoint;

    [Header("Zoom Settings")]
    public float zoomSize = 3f;
    public float zoomSpeed = 3f;

    [Header("Scene Change")]
    public string sceneToLoad = "QuestionScene";
    public float timeBeforeSceneLoad = 2f;

    private Vector3 originalCameraPosition;
    private float originalCameraSize;
    private bool zoomToComputer = false;
    private bool sceneLoadingStarted = false;

    void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera == null)
        {
            Debug.LogError("Main Camera is missing!");
            return;
        }

        originalCameraPosition = mainCamera.transform.position;
        originalCameraSize = mainCamera.orthographicSize;
    }

    void Update()
    {
        if (mainCamera == null) return;

        if (zoomToComputer && computerViewPoint != null)
        {
            Vector3 targetPosition = new Vector3(
                computerViewPoint.position.x,
                computerViewPoint.position.y,
                mainCamera.transform.position.z
            );

            mainCamera.transform.position = Vector3.Lerp(
                mainCamera.transform.position,
                targetPosition,
                Time.deltaTime * zoomSpeed
            );

            mainCamera.orthographicSize = Mathf.Lerp(
                mainCamera.orthographicSize,
                zoomSize,
                Time.deltaTime * zoomSpeed
            );
        }
        else
        {
            mainCamera.transform.position = Vector3.Lerp(
                mainCamera.transform.position,
                originalCameraPosition,
                Time.deltaTime * zoomSpeed
            );

            mainCamera.orthographicSize = Mathf.Lerp(
                mainCamera.orthographicSize,
                originalCameraSize,
                Time.deltaTime * zoomSpeed
            );
        }
    }

    public void ZoomToComputer()
    {
        zoomToComputer = true;

        if (!sceneLoadingStarted)
        {
            sceneLoadingStarted = true;
            Invoke(nameof(LoadQuestionScene), timeBeforeSceneLoad);
        }
    }

    public void ResetCamera()
    {
        zoomToComputer = false;
        sceneLoadingStarted = false;
        CancelInvoke(nameof(LoadQuestionScene));
    }

    void LoadQuestionScene()
    {
        SceneManager.LoadScene(sceneToLoad);
    }
}