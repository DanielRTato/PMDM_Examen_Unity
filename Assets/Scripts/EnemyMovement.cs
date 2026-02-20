using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public Transform player;
    private int rangoCerca = 5;

    private NavMeshAgent navMeshAgent;

    private enum State { Lejos, Cerca }
    private State estado = State.Lejos;

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player == null) return;

        float distancia = Vector3.Distance(transform.position, player.position);

        State nuevoEstado;
        if (distancia <= rangoCerca)
        {
            nuevoEstado = State.Cerca;
        }
        else
        {
            nuevoEstado = State.Lejos;
        }

        if (nuevoEstado != estado)
        {
            estado = nuevoEstado;
            Debug.Log("Estado: " + estado);
        }

        navMeshAgent.SetDestination(player.position);
    }
}