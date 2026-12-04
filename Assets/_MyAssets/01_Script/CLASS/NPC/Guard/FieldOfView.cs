using System;
using UnityEngine;

[RequireComponent(typeof(MeshFilter),(typeof(MeshRenderer)))]
public class FieldOfView : MonoBehaviour
{
    [SerializeField] private LayerMask _mask;
    private Mesh _mesh;
    private MeshRenderer _renderer;
    private Vector3 _origin = Vector3.zero;
    private float _startingAngle = 0f;
    private float _fov = 90f;
    private float _viewDistance = 10f;
    [SerializeField]private int _raycount = 50;

    private void Start()
    {
        _mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = _mesh;
        _renderer = GetComponent<MeshRenderer>();
    }

    private void LateUpdate()
    {
        float _angle = _startingAngle;
        float angleIncrease = _fov / _raycount;

        Vector3[] vertices = new Vector3[_raycount + 1 + 1];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[_raycount * 3];

        vertices[0] = transform.InverseTransformPoint(_origin);

        int vertexIndex = 1;
        int triangleindex = 0;
        for (int i = 0; i <= _raycount; i++)
        {
            float angleRad = _angle * (Mathf.PI / 180);

            Vector3 vertex;
            RaycastHit hit;
            Physics.Raycast(_origin,new Vector3(Mathf.Cos(angleRad),0, Mathf.Sin(angleRad)), out hit, _viewDistance, _mask);
            if (hit.collider == null)
            {
                vertex = _origin + new Vector3(Mathf.Cos(angleRad),0, Mathf.Sin(angleRad)) * _viewDistance;
            }
            else
            {
                vertex = hit.point;
            }
            vertices[vertexIndex] = transform.InverseTransformPoint(vertex);
            if (i > 0)
            {
                triangles[triangleindex] = 0;
                triangles[triangleindex + 1] = vertexIndex - 1;
                triangles[triangleindex + 2] = vertexIndex;

                triangleindex += 3;
            }

            vertexIndex++;
            _angle -= angleIncrease;
        }

        _mesh.vertices = vertices;
        _mesh.uv = uv;
        _mesh.triangles = triangles; 
        _mesh.RecalculateBounds();
    }
    public void SetShape(float fov, float viewDistance)
    {
        _fov = fov;
        _viewDistance = viewDistance;
    }

    public void SetOrigin(Vector3 origin)
    {
        this._origin = origin;
    }

    public void SetAimDirection(Vector3 aimDirection)
    {
        aimDirection = aimDirection.normalized;
        float n = Mathf.Atan2(aimDirection.z, aimDirection.x) * Mathf.Rad2Deg;
        if (n < 0) n += 360;
        _startingAngle = n + _fov/2;
    }

    public void ChangeMaterial(Material newMat)
    {
        _renderer.material = newMat;
    }
}
