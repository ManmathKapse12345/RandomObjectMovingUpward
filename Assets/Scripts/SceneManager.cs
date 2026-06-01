using UnityEngine;
using TMPro;
using System.Collections;

public class SceneManager : MonoBehaviour
{
    private const int numberOfCubes = 10;
    private int index;
    private int prev_index = -1;
    public GameObject[] cubes = new GameObject[numberOfCubes];
    public int[] selectionCount = new int[numberOfCubes];
    private Vector3[] originalPositions = new Vector3[numberOfCubes];
    private float speed = 3f;
    // private Vector3 currentPos;
    private Vector3 targetPos;
    private bool isMovingUpwards = true;
    private bool isCubeSelected = false;
    private bool isWaiting = false;
    private bool isSceneStopped = false;
    public TMP_Text label;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i=0;i<numberOfCubes;i++)
        {
            originalPositions[i] = cubes[i].transform.position;
            selectionCount[i] = 0;
        }
        label.text = "";
    }

    // Update is called once per frame
    void Update()
    {
        if (!isCubeSelected && !isSceneStopped)
        {
            do
            {
                index = Random.Range(0,numberOfCubes);
            }
            while(index == prev_index);
            if(selectionCount[index] >= 5)
            {
                isSceneStopped = true;
                Debug.Log("Scene stopped as cube " + index + " has been selected more than 5 times.");
                label.text = "Scene stopped as cube " + index + " has been selected more than 5 times.";
            }
            selectionCount[index] = selectionCount[index] + 1;
            prev_index = index;
            isCubeSelected = true;
        }
        targetPos = originalPositions[index] + Vector3.up*10f;
        if (isMovingUpwards && !isSceneStopped)
        {
            cubes[index].transform.position = Vector3.Lerp(cubes[index].transform.position, targetPos, speed * Time.deltaTime);
            if (Vector3.Distance(cubes[index].transform.position,targetPos) < 0.01f)
            {
                isMovingUpwards = false;
            }
        }
        else
        {
            cubes[index].transform.position = Vector3.Lerp(cubes[index].transform.position, targetPos + Vector3.down * 10f, speed * Time.deltaTime);
            if(Vector3.Distance(cubes[index].transform.position,originalPositions[index]) < 0.01f && !isWaiting && !isSceneStopped)
            {
                StartCoroutine(WaitAndSelectNewCube());
            }
        }
    }

    IEnumerator WaitAndSelectNewCube()
    {
        isWaiting = true;
        yield return new WaitForSeconds(2f);
        isMovingUpwards = true;
        isCubeSelected = false;
        isWaiting = false;
    }
}
