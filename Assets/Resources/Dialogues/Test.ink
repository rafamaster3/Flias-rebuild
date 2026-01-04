//REMEMBER: UPDATE stories/advicesNumber AND PrintStories/PrintAdvices

VAR storiesNumber = 3 //update amount of stories added
{ListStoriesAmount()}

VAR advicesNumber = 1 //update amount of advices added
{ListAdvicesAmount()}

-> intro

//Store stories as stitches to reference
=== stories ===
= s1
//ID and name if we can use it in C#
#ID: s1
#Name: Juguetes de cuerda

Te acuerdas una vez que fuimos a comprar regalos cerca de la Ópera? Por la Calle del Sol, que me quedé jugando con los muñequitos de cuerda en vez de comprar los regalos?
Y cuando llegamos a la casa me tiré al piso a jugar con el helicóptero muerta de la risa! Jua jua jua! Gateaba detrás del helicóptero en el pasillo tuyo y de Rosi, creo que los pollitos que compramos duraron harto tiempo.

-> options

= s2
#ID: s2
#Name: Burro y chuzo en Europa

La primera vez que fuimos por Europa en el 78 a visitar a Maria Teresa pasamos por Italia (Roma me pareció la ciudad más fea de todas, todos los edificios sucios y como viejos). Pero la mantequilla la servían en todas partes y me encantaba, burro y chuzo (chiuso) fueron las únicas palabras que aprendí, 
burro por la mantequilla que pedía siempre y chiuso porque lo decía en todas las puertas, no me acuerdo qué significaba.
-> options

= s3
#ID: s3
#Name: Roma sucia!

Pues en italia todas las ciudades sucias pero en cambio Lucerna era como un cuento de hadas, mijito eso era alrededor de un lago lleno de cisnes, uno se iba en balsa a las islitas y había cabañas y las personas todavía vestían los vestidos típicos con sus faldas y su colorido. Mejor dicho, todo un cuento.

-> options




//This knot choses a random story and returns dialogue to the parameter passed

=== advices ===
= s1
//ID and name if we can use it in C#
#ID: s1
#Name: Sin juzgar mijita

Es más fácil ver la paja en el ojo ajeno que la viga en el ojo propio, toca ser muy cuidadoso y pedirle a la virgencita que lo ilumine a uno para no pecar por orgulloso. Siempre hay que ponerse en los zapatos del otro. Criticar nunca es bueno mijito, diocito nos quiere a todos por igual y nos trajo por algo.

-> options






//This knot choses a random story and returns dialogue to the parameter passed

=== PrintStories(-> return_to) ===
{ shuffle:
    -     -> stories.s1
    -     -> stories.s2
    -     -> stories.s3
        
}

-> return_to

//This knot choses a random advice and returns dialogue to the parameter passed
=== PrintAdvices(-> return_to) ===
{ shuffle:
    -     -> advices.s1

        
}

-> return_to

===intro===

Hola!
Hola mijito! Qué rico verlo, le tengo unos dulcitos tome Jesús, María y José #Sp
Gracias mamá!

-> options

=== options ===
//Using Gather to loop always back to -> options (the gather is at the end and looks: "- -> options")

    + (others) 
        [Estoy buscando a los demás para la cena de navidad, los has visto?]
                Ada debe estar en la casa escuchando música
        
        ++ [Dónde está la casa?]
                En Chapinero, hacia el norte, cerca de mi Dulce Hogar
            
        ++ [Tengo más preguntas]

            ++ [Chao Mamá!]
                ->END    
        
    + (where) 
        [Y tú a dónde vas?]
            Voy a rezar con Rosita y ayudar a Marujita que está maluquita y les preparé un postre para compartir
        
            ++ [Y Rosita cómo sigue con su epilepsia?]
                    Ay el otro día tuvo un ataque, pobrecita pero no fue tan fuerte, ya tiene la lengua toda mordida, le llevo este trapito nuevo bien bello.
                

            ++ [Tengo más preguntas]

            ++ [Chao Mamá!]
                ->END
                
VAR unaOtra = "una"  
    + (story)
        [Cuéntame {unaOtra} historia]
            ~unaOtra = "otra"
            -> PrintStories(-> options)

    + (advice)
        [Mamita, me das un consejo?]
            ->PrintAdvices(-> options)
           
    + (bye)
        [Chao mamita!]
            ->END
        
- -> options     

=== function ListStoriesAmount
//Creates list w 10 slots to activate w/each story added
LIST storiesList = one, two, three, four, five, six, seven, eight, nine, ten

//Activates elements in storiesList using storiesNumber
~storiesList = (LIST_RANGE(LIST_ALL(storiesList),1,storiesNumber))

=== function ListAdvicesAmount
//Creates list w 10 slots to activate w/each story added
LIST advicesList = one, two, three, four, five, six, seven, eight, nine, ten

//Activates elements in storiesList using storiesNumber
~advicesList = (LIST_RANGE(LIST_ALL(advicesList),1,advicesNumber))