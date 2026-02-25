using System;
using System.Runtime.CompilerServices;
using System.Timers;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class Jugable_Player : Personaje
{
    private string color;

    private string habilidad;

    public string Color
    {
        get { return color; }
        set { habilidad = value; }

    }

    public string Habilidad
    {
        get { return Habilidad; }
        set { habilidad = value; }
    }

    public Jugable_Player(string col, string hab) : base(5f, 100f, 10f, "Personaje Jugable")

    {
        this.color = col;
        this.habilidad = hab;



    }

    public override void PresentarJugador()
    {
        base.PresentarJugador();
        Debug.Log($"El personaje {color} tiene una habilidad especial de {habilidad}");
    }

    public override void Atacar()
    {
        Debug.Log($"El Personaje Jugable usa su habilidad {habilidad} y tiene una fuerza de {Strong}");
    }

}

