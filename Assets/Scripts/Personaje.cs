using UnityEngine;

public class Personaje : MonoBehaviour
{

    private float speed;
    private float life;

    private float strong;

    private string type;


    public Personaje(float sp, float lf, float st, string tp)  //Este es el método constructor
    {
        this.type = tp;
        this.life = lf;
        this.strong = st;
        this.speed = sp;
    }


    // girls, los gett permiten hacer que las demás clases puedan acceder al dato.  

    public float Speed
    {
        get { return speed; }
        set { speed = value; }
    }

    //  sett acá está para evitar que la vida sea 0, es decir, es un párametro que se establece al correr el código.
    public float Life
    {
        get { return life; }
        set { life = Mathf.Max(0, value); } // La vida del muñeco no puede ser negativa
    }

    public float Strong
    {
        get { return strong; }
        set { strong = value; }
    }

    public string Type
    {
        get { return type; }
        set { type = value; }
    }

    //Estos virtual voids son para poder hacer los overrides en las subclases
    public virtual void PresentarJugador()
    {
        if (life > 0)
        {
            Debug.Log("Hola soy un " + type + "mi velocidad es " + speed + "y mi fuerza es " + strong);
        }

        else
        {
            Debug.Log("Papi, está es muerto, peló el guayo");
        }
    }

    public virtual void Atacar()
    {
        Debug.Log($"[{type}] Realiza un ataque con fuerza {strong}.");
    }

}
