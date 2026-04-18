using System;

public class Nodo {
    public int dato, altura;
    public Nodo izquierdo, derecho;

    public Nodo(int d) {
        dato = d;
        altura = 1;
    }
}

public class ArbolAVL {
    public Nodo raiz;

    // Obtener altura del nodo
    int ObtenerAltura(Nodo n) => n == null ? 0 : n.altura;

    // Obtener factor de equilibrio
    int GetFactorEquilibrio(Nodo n) => n == null ? 0 : ObtenerAltura(n.derecho) - ObtenerAltura(n.izquierdo);

    // Rotación a la derecha
    Nodo RotarDerecha(Nodo y) {
        Nodo x = y.izquierdo;
        Nodo T2 = x.derecho;
        x.derecho = y;
        y.izquierdo = T2;
        y.altura = Math.Max(ObtenerAltura(y.izquierdo), ObtenerAltura(y.derecho)) + 1;
        x.altura = Math.Max(ObtenerAltura(x.izquierdo), ObtenerAltura(x.derecho)) + 1;
        return x;
    }

    // Rotación a la izquierda
    Nodo RotarIzquierda(Nodo x) {
        Nodo y = x.derecho;
        Nodo T2 = y.izquierdo;
        y.izquierdo = x;
        x.derecho = T2;
        x.altura = Math.Max(ObtenerAltura(x.izquierdo), ObtenerAltura(x.derecho)) + 1;
        y.altura = Math.Max(ObtenerAltura(y.izquierdo), ObtenerAltura(y.derecho)) + 1;
        return y;
    }

    public Nodo Insertar(Nodo nodo, int dato) {
        if (nodo == null) return new Nodo(dato);

        if (dato < nodo.dato)
            nodo.izquierdo = Insertar(nodo.izquierdo, dato);
        else if (dato > nodo.dato)
            nodo.derecho = Insertar(nodo.derecho, dato);
        else return nodo;

        nodo.altura = 1 + Math.Max(ObtenerAltura(nodo.izquierdo), ObtenerAltura(nodo.derecho));
        int fe = GetFactorEquilibrio(nodo);

        // Caso Izquierda-Izquierda
        if (fe < -1 && dato < nodo.izquierdo.dato) return RotarDerecha(nodo);

        // Caso Derecha-Derecha
        if (fe > 1 && dato > nodo.derecho.dato) return RotarIzquierda(nodo);

        // Caso Izquierda-Derecha
        if (fe < -1 && dato > nodo.izquierdo.dato) {
            nodo.izquierdo = RotarIzquierda(nodo.izquierdo);
            return RotarDerecha(nodo);
        }

        // Caso Derecha-Izquierda
        if (fe > 1 && dato < nodo.derecho.dato) {
            nodo.derecho = RotarDerecha(nodo.derecho);
            return RotarIzquierda(nodo);
        }

        return nodo;
    }

    public void PreOrden(Nodo nodo) {
        if (nodo != null) {
            Console.Write(nodo.dato + " ");
            PreOrden(nodo.izquierdo);
            PreOrden(nodo.derecho);
        }
    }
}

// Ejemplo de uso
class Program {
    static void Main() {
        ArbolAVL arbol = new ArbolAVL();
        arbol.raiz = arbol.Insertar(arbol.raiz, 10);
        arbol.raiz = arbol.Insertar(arbol.raiz, 20);
        arbol.raiz = arbol.Insertar(arbol.raiz, 30); // Aquí ocurrirá una rotación

        Console.WriteLine("Recorrido Preorden del árbol balanceado:");
        arbol.PreOrden(arbol.raiz);
    }
}