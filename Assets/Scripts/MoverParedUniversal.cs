using UnityEngine;

public class MoverParedUniversal : MonoBehaviour
{
    public enum Eje { X, Y, Z }
    public Eje ejeMovimiento = Eje.Z; // Puedes elegir el eje desde el Inspector
    public float velocidad = 2.0f;
    public float distancia = 3.0f;

    private Vector3 posInicial;

    void Start() { posInicial = transform.position; }

    void Update()
    {
        float offset = Mathf.Sin(Time.time * velocidad) * distancia;
        Vector3 nuevaPos = posInicial;

        if (ejeMovimiento == Eje.X) nuevaPos.x += offset;
        else if (ejeMovimiento == Eje.Y) nuevaPos.y += offset;
        else if (ejeMovimiento == Eje.Z) nuevaPos.z += offset;

        transform.position = nuevaPos;
    }
}