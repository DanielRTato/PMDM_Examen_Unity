# Examen Unity

Autor: Daniel Rodríguez Tato

## A) Detección de contacto entre Player y Enemy

Dentro del script PlayerController tengo dos métodos llamados OnCollisionEnter y OnCollisionExit para detectar el inicio y el fin del contacto entre los dos.
Este script se añade al objeto Player y al objeto Enemy le añadimos el tag "Enemy" 

```csharp
private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
          Debug.Log("Contacto entre la bola y el cubo");
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Ya dejó de tocar");
        }
    }
```

### ¿Que variantes puedes usar?

Tengo dos formas principalmente para hacerlo. Utilizando los métodos OnCollision o OnTrigger.
Ambos comparten los métodos Enter, Stay y Exit.

OnCollision (todos utilizan un collider normal sin triggers y con Rigidbody):
- OnCollisionEnter: Se activa al iniciar el contacto.
- OnCollisionStay: Cada frame mientras dure el contacto
- OnCollisionExit: Se activa al terminar el contacto.

OnTrigger (el collider con Is trigger activado):
- OnTriggerEnter: Al entrar en el trigger
- OnTriggerStay: Cada frame dentro del trigger
- OnTriggerExit: AL salir del trigger.

Yo en este ejercicio estoy usando OnCollisionEnter y OnCollisionExit ya que ambos objetos tienen cuerpo físico.

---

## B) El enemy persigue al Player y tiene estados

Para conseguir que el enemigo persiga al Player creé el script EnemyMovement y se lo añadí al enemy.
Con NavMeshAgent sigue la posición del player y enum Estado gestiona los dos estados (Cerca, Lejos).

Dentro del método Update se calcula cada frame la distancia entre el Player y el Enemy. Si es menor a rangoCerca (5)
cambia el estado a Cerca, si no el estado es Lejos. rangoCerca es la variable privada
que creé para determinar cuándo considero que el enemigo está cerca.


```csharp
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
```
---

### Otros ajustes
- El suelo (Ground) es un plano que tiene un NavMesh dándole a Bake, para que el NavMeshAgent del enemigo pueda calcular la ruta al Player.
- El Enemy tiene un componente NavMeshAgent
- Al Enemy le asigno el transform del Player 
- El enemy tiene un tag "Enemy" para saber cuando está en contacto con el y no con otra cosa.
