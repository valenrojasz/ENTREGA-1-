using Unity.VisualScripting;
using UnityEngine;

public class Enemigo : Personaje
{


    private string tipoEnemigo;

    public string TipoEnemigo
    {
        get { return tipoEnemigo; }
        set { tipoEnemigo = value; }
    }

    public Enemigo(string tipoEnem) : base(3f, 80f, 12f, "Enemigo")
    {
        this.tipoEnemigo = tipoEnem;
    }

    public override void Atacar()
    {
        Debug.Log($"El eemigo {tipoEnemigo} ataca con una fuerza de {Strong}");
    }

}






