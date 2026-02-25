using UnityEngine;

// Adjunta este script a un GameObject vacío en la escena (ej: "GameManager")
public class GameManager : MonoBehaviour
{
    void Start()
    {
        Debug.Log("========== INICIO DEL JUEGO ==========");

        // ---- Instancias ----
        Jugable_Player jugador = new Jugable_Player("Azul", "Tiro de fuego");
        Enemigo enemigo = new Enemigo("Orco");
        Npcs npc = new Npcs("Aldeano Luis", "¡Cuidado con los orcos del norte!");

        // ---- Presentación de cada personaje ----
        Debug.Log("----- Jugador -----");
        jugador.PresentarJugador();

        Debug.Log("----- Enemigo -----");
        enemigo.PresentarJugador();

        Debug.Log("----- NPC -----");
        npc.PresentarJugador();

        // ---- Simulación de ataques ----
        Debug.Log("===== RONDA DE COMBATE =====");
        jugador.Atacar();
        enemigo.Atacar();
        npc.Atacar();

        // ---- Polimorfismo: array de Personaje ----
        //Debug.Log("===== POLIMORFISMO =====");
        Personaje[] personajes = { jugador, enemigo, npc };

        foreach (Personaje p in personajes)
        {
            p.Atacar(); // Cada uno ejecuta su propio override
        }

        Debug.Log("========== FIN ==========");
    }
}
