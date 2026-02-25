using UnityEngine;

public class Npcs : Personaje
{
    private string nombre;
    private string frase;

    public string Nombre
    {
        get { return nombre; }
        set { nombre = value; }
    }

    public string Frase
    {
        get { return frase; }
        set { frase = value; }
    }

    public Npcs(string nm, string fr) : base(5f, 15f, 3f, "NPC")
    {
        this.nombre = nm;
        this.frase = fr;
    }

    public override void PresentarJugador()
    {
        Debug.Log($"Soy un {nombre}, te voy a guiar, no peleo porque mi ataque solo es de {Strong}");
    }


}
