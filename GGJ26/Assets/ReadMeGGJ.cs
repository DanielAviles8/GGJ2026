using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReadMeGGJ : MonoBehaviour
{
    //Pasos a seguir en el proyecto de la GGJ26 con fecha de 29/01/26


    /*
    
    Indice
    -Packages
    -NO TOCAR
    -Añadir comportamiento al enemigo y añadir inputs al player
    -Los scripts que se modificaran para añadir cosas como animaciones
    -PREFABS
    -Notas

    //Packages en el proyecto
    -AI Navigation
    -Input System (IMPORTANTISIMO)
    -ProBuilder
    -Smooth Camera Shaker (https://assetstore.unity.com/packages/tools/camera/smooth-camera-shaker-162991)


    //NO TOCAR
    -Todos los codigos que estan dentro de la carpeta de StateMachine>IA>_Code
    -EnemyState.CS dentro de la carpeta IA>_Code
    -InputActionsHolder.CS asi como su ScriptableObject dentro de la carpeta InputActions>_Code
    -GameInputACtions.CS dentro de la carpeta InputActions>_Code (El asset de InputActions si se puede editar desde el inspector)
    -Nada dentro de la carpeta de CameraShaker
    
    //Pasos a seguir si se quiere agregar un estado mas al enemigo o agregar otro input al player
    -Enemy.CS Carpeta IA>_Code (Añadir Animaciones y Transiciones de Estado al enemigo)
    -Si se le quiere añadir un estado al enemigo, como los que ya tiene de Patrulla y Persecusion:
        Crear un script en la Carpeta States>IA>_Code que contenga lo siguiente:
            
            using System.Collections;
            using System.Collections.Generic;
            using UnityEngine;

            public class ExampleState : EnemyState
            {
                public ExampleState(Enemy controller) : base(controller) { }
                public override void OnEnter()
                {
                    Controller.EnteringExampleState();
                }
                public override void Update()
                {
                    Controller.UpdatingExampleState();
                }
                public override void OnExit()
                {
        
                }
            }
        Despues en el Enemy.CS añadir sus Metodos Override (public void EnteringExampleState, etc) y en el metodo de hasta abajo declarar el estado y añadir la transicion de estados de la siguiente manera:
        
        var exampleState = new ExampleState(this);
        StateMachine.AddTransition(El estado en el que se encuentra, al que llegara, new FuncPredicate(() => La variable o metodo que genere la transicion, el cual es casi siempre un bool == true o false dependiendo));
    
    -Si se quiere agregar un input adicional al player (poner pausa, etc) dentro de InputActions>_Code se encuentra un Asset llamado GameInputActions(no es el script) el cual al darle click, en el inspector dice Open, se abre un menu y unicamente se añade la accion como estan las demas, diferenciandose si son de valor, boton, mantener presionado, etc
    -La manera de implementar un InputAction es como se muestra en el codigo MaskBehaviour.CS dentro de la carpeta Player>_Code, de igual modo aqui pongo un ejemplo
        -Declarar las inputActions al inicio
            [SerializeField] private InputActionsHolder _inputAcionsHolder;
            private GameInputActions _gameInputActions;
        -El metodo OnDestroy y Prepare para que se suscriba y se desuscriba siempre que empiece/termine la escena
            private void OnDestroy()
            {
                _gameInputActions.Player.ExampleAction.performed -= MetodoDeLaAccion;
            }
            private void Prepare
            {
                _gameInputActions = _inputAcionsHolder._GameInputActions;
                _gameInputActions.Player.ExampleAction.performed += MetodoDeLaAccion;
            }
        -Siempre llamar al metodo Prepare() en el Start
            void Start()
            {
                Prepare();
            }
        -Por ultimo el metodo con el que se genera la accion con un callback al inputactions
            public void MetodoDeLaAccion(InputAction.CallbackContext ctx)
            {
                Aqui va lo que se hara cuando se lleve a cabo la accion
            }
    -Por ultimo, en el inspector aparecera un slot vacio para el InputActionsHolder, ahi va el ScriptableObject que esta en InputActions>_Code
    
    //Scripts a modificar para terminar el proyecto (en cada uno de esos scripts viene comentado las partes a modificar)
    MaskBehaviour.CS Carpeta Player>_Code (En el metodo ToggleMask esta lo que pasa cuando se pone/quita la mascara, por si quieren cambiar los efectos de luz, añadir animaciones, etc)
    PlayerMovementController.CS Player>_Code (En el metodo MovePlayer añadir las animaciones del jugador cuando se mueva)
    WinCondition.CS Player>_Code (En el metodo EndSequence añadir lo que sea que quieran que pase cuando se recogen todas las llaves, por el momento solamente cambia el filtro de la camara a rojo y a su vez la static bool AllKeysCollected hace que en CameraBehaviour se genere el CameraShake)
    Para cambiar las Particulas de cuando se pone la mascara, en el prefab Key, esta el slot para cambiarlas


    //El unico prefab que requiere mencion es el del ClosetProp, ya que todos los props deben de tener los mismos codigos, pero al no poder trabajar mas porque no se cuales son los demas modelos.
    Los props deben contener el PropInteraction.CS de la carpeta Player>_Code, ya que con ese script se interactua con el para que se mueva con su animacion, cada prop necesitara su propia animacion y animator, el de este prefab solo funciona para este prefab
    Debe haber animaciones nuevas para cada prop, pero para que el NavMesh se actualice bien como esta en el script, la animacion debe de durar exactamente 1 segundo, como son de abrir puertas o tirar cosas, 1 segundo basta
    Para animar facilmente en Unity cuando se seleccione el prop que se desee animar en la ventana escena del editor en la parte superior izquierda te muestra donde esta su handler, si en pivote o en centro, con pivote es mas facil animar solo haciendo una animacion sencilla con el parametro Rotate
    Por ultimo en el Animator se debe estar primero en Idle, em parametros añadir un bool de nombre "Move", despues añadir una transicion que de condicion tenga que "Move" es true, y ya despues de eso el Estado nuevo con la animacion del prop dentro
    
    //Notas:
    -Use un fog, para simular como se veria el juego y que fuera legible aun, si quieren modificarlo/quitarlo, Window>Rendering>Lightning>Environment>Other Settings
    -Cada Prop, pared, puerta, etc que se añada al nivel, tiene que tener el Layer de Level para que el NavMesh funcione bien
    -Para que el NavMesh se Bakee de la manera correcta siempre tiene que estar en IncludeLayeres Level palomeado y Player y Key sin la palomita

    Suerte chicos, Confi fuera ?


    */
}
