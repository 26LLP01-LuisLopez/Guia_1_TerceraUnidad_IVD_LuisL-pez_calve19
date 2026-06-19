Algoritmo leccion16_acti2_inc1
	
	
    Definir indice, cantidadMayoresEdad Como Entero
	Dimension edadesPersonas[8]
    cantidadMayoresEdad <- 0
	
    Para indice <- 1 Hasta 7 Hacer
        Escribir "Ingrese la edad de la persona ", indice, ": "
        Leer edadesPersonas[indice]
		
        Si edadesPersonas[indice] >= 18 Entonces
            cantidadMayoresEdad <- cantidadMayoresEdad + 1
        FinSi
    FinPara
	
    Escribir "Cantidad de personas mayores de edad: ", cantidadMayoresEdad

FinAlgoritmo
