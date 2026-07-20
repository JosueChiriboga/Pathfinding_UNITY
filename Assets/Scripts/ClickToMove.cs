using UnityEngine;
using UnityEngine.AI; // Necesario para el sistema de navegación

public class ClickToMove : MonoBehaviour
{
    private NavMeshAgent agent;

    void Start()
    {
        // Obtenemos el componente NavMeshAgent que añadimos al Agente
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // Si haces clic izquierdo (0 es el botón principal del mouse)
        if (Input.GetMouseButtonDown(0))
        {
            // Creamos un rayo desde la cámara hasta donde hiciste clic
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            // Si el rayo toca el suelo (NavMesh)
            if (Physics.Raycast(ray, out hit))
            {
                Debug.Log("Clic detectado en: " + hit.collider.name); // Esto te dirá qué objeto estás tocando
                agent.SetDestination(hit.point);
            }
            else
            {
                Debug.Log("No se detectó ningún objeto con Collider");
            }
        }
    }
}