using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

public class SC_Player : MonoBehaviour
{
    [SerializeField] private SC_CellButtons _cellButtons;

    [SerializeField] private PlayerInput _playerInput;
    [SerializeField] private Tilemap _tilemap;
    [SerializeField] private Transform _objectsParent;
    [SerializeField, Min(0.1f)] private float _moveSpeed = 5f;
    [SerializeField] private bool _onlyOnCellsWithObject = true;

    private readonly HashSet<Vector2Int> _cellsWithObject = new();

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

        RefreshObjectCells();
    }

    private void Update()
    {
        if (SC_EventManager.Instance != null &&
            SC_EventManager.Instance.IsEventActive)
            return;

        if (_clickAction.WasPressedThisFrame())
        {
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
                return;

            SetTargetFromClick(_pointAction.ReadValue<Vector2>());
        }

        MoveToTarget();
    }

    public void RefreshObjectCells()
    {
        _cellsWithObject.Clear();

        Transform parent = _objectsParent != null ? _objectsParent : _tilemap.transform;

        foreach (Transform child in parent)
        {
            Vector3Int cell = _tilemap.WorldToCell(child.position);
            _cellsWithObject.Add(new Vector2Int(cell.x, cell.y));
        }
    }

    private void SetTargetFromClick(Vector2 mousePosition)
    {
        Ray ray = _camera.ScreenPointToRay(mousePosition);
        Plane plane = new Plane(Vector3.up, transform.position);

        if (!plane.Raycast(ray, out float distance))
            return;

        Vector3Int cell = _tilemap.WorldToCell(ray.GetPoint(distance));

        if (_onlyOnCellsWithObject && !_cellsWithObject.Contains(new Vector2Int(cell.x, cell.y)))
            return;

        Vector3Int playerCell = _tilemap.WorldToCell(_target);
        if (cell == playerCell)
        {
            if (_cellButtons.gameObject.activeSelf)
                _cellButtons.HideButtons();
            else
                _cellButtons.ShowButtons();
        }
        else
        {
            _cellButtons.HideButtons();
        }

        _target = _tilemap.GetCellCenterWorld(cell);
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
            _moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target) <= 0.001f)
        {
            if (SC_EventManager.Instance != null)
                SC_EventManager.Instance.ShowRandomEvent();
        }
    }
}