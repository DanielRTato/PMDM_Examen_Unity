using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public Transform player;
    private int rangoCerca = 5;

    private NavMeshAgent navMeshAgent;

    private enum Estado { Lejos, Cerca }
    private Estado estado = Estado.Lejos;

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player == null) return;

        float distancia = Vector3.Distance(transform.position, player.position);

        Estado nuevoEstado;
        if (distancia <= rangoCerca)
        {
            nuevoEstado = Estado.Cerca;
        }
        else
        {
            nuevoEstado = Estado.Lejos;
        }

        if (nuevoEstado != estado)
        {
            estado = nuevoEstado;
            Debug.Log("Estado: " + estado);
        }

        navMeshAgent.SetDestination(player.position);
    }
}