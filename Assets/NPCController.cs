using UnityEngine;
using UnityEngine.AI;

public class NPCController : MonoBehaviour
{
    // Define los estados del NPC
    public enum EstadoNPC
    {
        Patrullar,
        Perseguir,
        Atacar
    }

    // Variables públicas para configurar en Unity
    public EstadoNPC estadoActual;
    public Transform jugador;
    public float rangoDeDeteccion = 10f;
    public float rangoDeAtaque = 2f;

    // Componente de navegación
    private NavMeshAgent navMeshAgent;

    // Variables para el patrullaje
    public Transform[] waypoints;
    private int waypointActualIndex = 0;

    void Start()
    {
        // Obtener el componente NavMeshAgent
        navMeshAgent = GetComponent<NavMeshAgent>();
        // Establecer el estado inicial
        estadoActual = EstadoNPC.Patrullar;
    }

    void Update()
    {
        // Lógica de transiciones: Revisar la distancia al jugador
        float distanciaAlJugador = Vector3.Distance(transform.position, jugador.position);

        if (distanciaAlJugador <= rangoDeAtaque)
        {
            estadoActual = EstadoNPC.Atacar;
        }
        else if (distanciaAlJugador < rangoDeDeteccion)
        {
            estadoActual = EstadoNPC.Perseguir;
        }
        else
        {
            estadoActual = EstadoNPC.Patrullar;
        }

        // Lógica de cada estado
        switch (estadoActual)
        {
            case EstadoNPC.Patrullar:
                Patrullar();
                break;
            case EstadoNPC.Perseguir:
                Perseguir();
                break;
            case EstadoNPC.Atacar:
                Atacar();
                break;
        }
    }

    // Comportamiento de Patrullar
    void Patrullar()
    {
        if (waypoints.Length == 0) return;

        // Si el NPC ha llegado al waypoint actual, pasa al siguiente
        if (!navMeshAgent.pathPending && navMeshAgent.remainingDistance < 0.5f)
        {
            waypointActualIndex = (waypointActualIndex + 1) % waypoints.Length;
            navMeshAgent.SetDestination(waypoints[waypointActualIndex].position);
        }
    }

    // Comportamiento de Perseguir
    void Perseguir()
    {
        navMeshAgent.SetDestination(jugador.position);
    }

    // Comportamiento de Atacar
    void Atacar()
    {
        // Aquí puedes detener el movimiento y ejecutar tu lógica de ataque
        navMeshAgent.isStopped = true;
        // Código para animación, daño al jugador, etc.
        Debug.Log("Atacando al jugador!");
    }
}