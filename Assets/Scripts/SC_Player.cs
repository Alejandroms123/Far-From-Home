using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

public class SC_Player : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SC_CellButtons _cellButtons;
    [SerializeField] private SC_StatsSliders _statsSliders;

    [SerializeField] private PlayerInput _playerInput;
    [SerializeField] private Tilemap _tilemap;
    [SerializeField] private Transform _objectsParent;

    [Header("Movement")]
    [SerializeField, Min(0.1f)] private float _moveSpeed = 5f;
    [SerializeField] private bool _onlyOnCellsWithObject = true;

    [Header("Blocked Layers")]
    [SerializeField] private LayerMask _blockedLayers;

    [Header("Movement Cost")]
    [SerializeField, Min(0f)] private float _energyCost = 0.05f;
    [SerializeField, Min(0f)] private float _timeCost = 0.25f;

    [Header("Audio")]
    [SerializeField] private AudioSource _movementAudioSource;

    private readonly HashSet<Vector2Int> _cellsWithObject = new();
    private readonly HashSet<Vector2Int> _blockedCells = new();

    private Camera _camera;
    private InputAction _pointAction;
    private InputAction _clickAction;
    private Vector3 _target;

    private void Start()
    {
        _camera = Camera.main;
        _target = transform.position;

        _pointAction = _playerInput.actions["UI/Point"];
        _clickAction = _playerInput.actions["UI/Click"];

        _pointAction.Enable();
        _clickAction.Enable();

        if (_movementAudioSource != null)
        {
            _movementAudioSource.playOnAwake = false;
            _movementAudioSource.loop = false;
        }

        RefreshObjectCells();
    }

    private void Update()
    {
        bool isEventActive =
            SC_EventManager.Instance != null &&
            SC_EventManager.Instance.IsEventActive;

        if (!isEventActive && _clickAction.WasPressedThisFrame())
        {
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
            {
                MoveToTarget();
                return;
            }

            SetTargetFromClick(_pointAction.ReadValue<Vector2>());
        }

        MoveToTarget();
    }

    public void RefreshObjectCells()
    {
        _cellsWithObject.Clear();
        _blockedCells.Clear();

        Transform parent = _objectsParent != null
            ? _objectsParent
            : _tilemap.transform;

        foreach (Transform child in parent)
        {
            Vector3Int cell = _tilemap.WorldToCell(child.position);
            Vector2Int cellPosition = new Vector2Int(cell.x, cell.y);

            _cellsWithObject.Add(cellPosition);

            if (HasBlockedLayer(child))
                _blockedCells.Add(cellPosition);
        }
    }

    private bool HasBlockedLayer(Transform obj)
    {
        if ((_blockedLayers.value & (1 << obj.gameObject.layer)) != 0)
            return true;

        foreach (Transform child in obj)
        {
            if (HasBlockedLayer(child))
                return true;
        }

        return false;
    }

    private void SetTargetFromClick(Vector2 mousePosition)
    {
        Ray ray = _camera.ScreenPointToRay(mousePosition);
        Plane plane = new Plane(Vector3.up, transform.position);

        if (!plane.Raycast(ray, out float distance))
            return;

        Vector3Int cell = _tilemap.WorldToCell(ray.GetPoint(distance));
        Vector2Int targetCell = new Vector2Int(cell.x, cell.y);

        if (_onlyOnCellsWithObject &&
            !_cellsWithObject.Contains(targetCell))
            return;

        Vector3Int playerCell = _tilemap.WorldToCell(_target);

        if (cell == playerCell)
        {
            if (_cellButtons.gameObject.activeSelf)
                _cellButtons.HideButtons();
            else
                _cellButtons.ShowButtons();

            return;
        }

        if (!IsAdjacentCell(playerCell, cell))
            return;

        if (_blockedCells.Contains(targetCell))
            return;

        _cellButtons.HideButtons();

        _target = _tilemap.GetCellCenterWorld(cell);

        ApplyMovementCost();

        if (_movementAudioSource != null)
            _movementAudioSource.Play();
    }

    private bool IsAdjacentCell(Vector3Int currentCell, Vector3Int targetCell)
    {
        Vector3 currentCenter = _tilemap.GetCellCenterWorld(currentCell);

        float nearestDistance = float.MaxValue;

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0)
                    continue;

                Vector3Int neighbor = new Vector3Int(
                    currentCell.x + x,
                    currentCell.y + y,
                    currentCell.z
                );

                float distance = Vector3.Distance(
                    currentCenter,
                    _tilemap.GetCellCenterWorld(neighbor)
                );

                nearestDistance = Mathf.Min(nearestDistance, distance);
            }
        }

        float targetDistance = Vector3.Distance(
            currentCenter,
            _tilemap.GetCellCenterWorld(targetCell)
        );

        return targetDistance <= nearestDistance * 1.01f;
    }

    private void ApplyMovementCost()
    {
        if (_statsSliders != null)
            _statsSliders.ApplyChanges(0f, 0f, 0f, -_energyCost);

        if (SC_DayNight.Instance != null)
            SC_DayNight.Instance.AddTime(_timeCost);
    }

    private void MoveToTarget()
    {
        Vector3 position = transform.position;
        Vector3 target = new Vector3(_target.x, position.y, _target.z);

        if (Vector3.Distance(position, target) <= 0.001f)
            return;

        transform.position = Vector3.MoveTowards(
            position,
            target,
            _moveSpeed * UnityEngine.Time.deltaTime
        );
    }
}