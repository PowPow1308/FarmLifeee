using System.Collections;
using UnityEngine;

public class SimpleBuilding : MonoBehaviour
{
    [Header("Building Data")]
    public BuildingData buildingData;

    [Header("Grid References")]
    public GameObject gridHighlight;
    public Material validMat;
    public Material invalidMat;

    // Kích thước box check va chạm (chỉnh theo size building của bạn)
    public Vector3 buildingCheckSize = new Vector3(2.5f, 1f, 2.5f);

    private GameObject preview;
    private bool isPlacing = false;
    private float currentRotation = 0f;
    private bool canPlace = false;

    void Update()
    {
        if (!isPlacing) return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit[] hits = Physics.RaycastAll(ray);

        bool foundGrid = false;
        Vector3 gridPoint = Vector3.zero;

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.CompareTag("grid"))
            {
                foundGrid = true;
                gridPoint = hit.point;
                break;
            }
        }

        if (foundGrid)
        {
            Vector3 snapPos = SnapToGrid(gridPoint);

            preview.transform.position = snapPos;
            gridHighlight.transform.position = new Vector3(snapPos.x, 0.1f, snapPos.z);

            bool isBlocked = IsPositionBlocked(snapPos);

            if (!isBlocked)
            {
                gridHighlight.GetComponent<Renderer>().material = validMat;
                canPlace = true;
            }
            else
            {
                gridHighlight.GetComponent<Renderer>().material = invalidMat;
                canPlace = false;
            }
        }
        else
        {
            gridHighlight.GetComponent<Renderer>().material = invalidMat;
            canPlace = false;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            currentRotation += 90f;
            preview.transform.rotation = Quaternion.Euler(0, currentRotation, 0);
        }

        if (Input.GetMouseButtonDown(0) && canPlace)
        {
            if (!GoldSysTem.Instance.SpendGold(buildingData.cost))
            {
                Debug.Log("Không đủ tiền!");
                return;
            }

            Vector3 pos = SnapToGrid(preview.transform.position);
            StartCoroutine(BuildProcess(pos));
            Destroy(preview);
            gridHighlight.SetActive(false);
            isPlacing = false;
        }
    }

    bool IsPositionBlocked(Vector3 snapPos)
    {
        Vector3 checkCenter = new Vector3(snapPos.x, buildingCheckSize.y / 2f, snapPos.z);

        Collider[] colliders = Physics.OverlapBox(
            checkCenter,
            buildingCheckSize / 2f,
            Quaternion.Euler(0, currentRotation, 0)
        );

        foreach (Collider col in colliders)
        {
            if (col.CompareTag("grid")) continue;
            if (preview != null && col.transform.IsChildOf(preview.transform)) continue;
            if (col.gameObject == gridHighlight) continue;
            return true;
        }

        return false;
    }

    public void StartPlacing()
    {
        isPlacing = true;
        preview = Instantiate(buildingData.prefab);
        gridHighlight.SetActive(true);
    }

    Vector3 SnapToGrid(Vector3 position)
    {
        float gridSize = 3f;
        float x = Mathf.Round(position.x / gridSize) * gridSize;
        float z = Mathf.Round(position.z / gridSize) * gridSize;
        return new Vector3(x, 0, z);
    }

    IEnumerator BuildProcess(Vector3 pos)
{
    yield return new WaitForSeconds(buildingData.timeBuild);
    Instantiate(buildingData.prefab, pos, Quaternion.Euler(0, currentRotation, 0));

    // Truyền thêm prefab vào
    Inventory.Instance.AddItem(buildingData.id, buildingData.buildingName, 
    buildingData.icon, buildingData.prefab);
}
}