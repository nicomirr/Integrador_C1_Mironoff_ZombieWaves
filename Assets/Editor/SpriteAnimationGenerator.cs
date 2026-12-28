using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

public class SpriteAnimationGenerator : AssetPostprocessor
{
    private const string SPRITES_FOLDER = "Assets/Art/Sprites/Characters/";
    private const string ANIMATIONS_FOLDER = "Assets/Art/Animations/";
    private const string ENUM_PATH = "Assets/Scripts/Core/Enums/AnimationStateType.cs";
    private const string LOOP_SUFFIX = "_loop";

    private const int FRAMES_PER_DIRECTION = 15;
    private const int DIRECTIONS_COUNT = 8;
    private const int FPS = 12;

    private const int RANGE_ANIMATION_SPEED = 3;

    private static readonly string[] DIRECTIONS =
    {
        "E", "SE", "S", "SW", "W", "NW", "N", "NE"
    };

    //Método de la clase base AssetPostprocessor. Se llama al terminar de procesarse una acción referente a assets (importación,
    //cambio de lugar de assets, borrado de assets, etc). Por cada acción que se haga respecto a assets, se va a llamar este
    //método. Este método recibe 4 arreglos donde estarán guardados los paths de los assets involucrados en la operatoria. Algunos estaran 
    //llenos y otros vacíos (por ejemplo, si se borro assets, el unico array con elementos será "deletedAssets", si se importan
    //o reimportan assets, el único arreglo con elementos sera "importedAssets", etc). Este acceso a paths de los assets, tras procesamiento
    //de estos, nos permite realizar operatorias a partir de dichos paths.
    //ESTE MÉTODO SE EJECUTA DESPUES DE TODA LA OPERATORIA REALIZADA POR SPRITESHEETIMPORTER, EL CUAL DEJA LOS SPRITES YA CORTADOS EN PARTES
    //Y LISTOS PARA LA CONSTRUCCIÓN DE UNA ANIMACIÓN.
    private static void OnPostprocessAllAssets(string[] importedAssets,
        string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
    {
        bool generateEnum = false;

        foreach (string path in importedAssets)
        {
            if (!path.StartsWith(SPRITES_FOLDER))
                continue;

            if (!path.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                continue;

            //enviamos cada path compatible, y generamos las animaciones correspondientes
            GenerateAnimations(path);
            generateEnum = true;
        }

        if (generateEnum)
        {
            EditorApplication.delayCall -= GenerateAnimationEnum;
            EditorApplication.delayCall += GenerateAnimationEnum;
        }
    }

    //Este método se encarga de generar los 8 animation clip que corresponden al spritesheet. 
    //Recupera al AnimatorController correspondiente, en caso de este existir.
    //En caso contrario, crea un nuevo AnimatorController. Una vez que se disponde del AnimatorController
    //(ya existe o recien creadi) se agrega la animación, o se la actualiza, si esta existia

    private static void GenerateAnimations(string spriteSheetPath)
    {
        //Con AssetDatabase.LoadAllAssetsAtPath recuperamos los assets asociados al path que llega como
        //parámetro. El path que llega a este método es un path que corresponde a assets recién
        //importados (o reimportados), que cumplen con ciertos requisitos necesarios (estar en el
        //path correcto y ser un archivo de tipo .png). Con ".OfType<Sprite>"
        //nos aseguramos de que los assets que recuperamos, con fines de guardarlos en un arreglo,
        //sean sprites.
        //Luego, mediante LINQ se ordenan los sprites. Acá es importante destacar que ya contamos
        //con los sprites recortados en partes, gracias al script SpriteSheetImporter, el cual termina
        //todas sus operatorias previo al llamado del método "OnPostprocessAllAssets", el cual es
        //llamado por Unity tras terminado el proceso referente al manejo de assets que estaba
        //aconteciendo. Para el mencionado ordenamiento de sprites, se hace uso de la propiedad rect.
        //Ya tenemos las texturas (spritesheets) recortadas, los sprites son los frames singulares
        //que quedaron tras el recorte. De este modo, lo que hacemos es ordenar los frames que componen
        //a la totalidad de una textura. La propiedad "rect" nos devuelve el rectángulo del sprite, el
        //cual contiene tanto la posición (x,y) como las dimensiones (width, height) del sprite dentro
        //de la textura original (spritesheet). La propiedad "rect.y" nos devuelve la posición
        //en "y" del sprite en cuestión. La propiedad "rect.x" nos devuelve la posición en "x" del
        //sprite. En tanto el path que llega acá es literalmente una ruta que apunta a una textura/spritesheet,
        //lo que sucede acá es que recuperamos los frames o partes de las cuales se compone dicha textura
        //(sprites), previamente generados y asociados a ese path. Recordemos que dicha composición
        //(cantidad y demás) se determina en el script SpriteSheetImporter en el cual recortamos
        //la textura haciendo uso de ciertas reglas y dimensiones. OrderByDescending ordena de mayor
        //a menor, y ThenBy ordena de menor a mayor. De esta manera, los primeros elementos del arreglo
        //serán aquellos que presenten una Y más grande, independientemente de su posición en X.
        //OrderByDescending ordena de mayor a menor haciendo uso de la posición en Y. En caso de
        //encontrarse con otro sprite en una misma posición en Y, para determinar cuál sprite va primero
        //en el array, se hace uso del ThenBy, el cual, en este caso, instrumenta a la posición en X de
        //cada sprite para terminar de determinar el ordenamiento de cada uno de los sprites.
        //El ordenamiento ThenBy tendrá en cuenta que se ordene de menor a mayor, funcionando
        //exclusivamente como criterio de desempate, sin alterar la prioridad del ordenamiento en Y.
        //Este ordenamiento lo realizamos en tanto los spritesheets (texturas) cuentan con múltiles 
        //direcciones (Norte, Sur, Este, Oeste, Sudeste, Noroeste, etc). En este caso en particular
        //hay 8 direcciones posibles, cada direccion se compone de 15 frames, por lo cual nuestro
        //spritesheet se encuentra compuesto por 8 filas (Y) y 15 columnas (X). Cada fila es 
        //una orientación distinta, y cada columnna es un frame que compone a la dirección en cuestión.
        //Con este ordenamiento que realizamos, obtenemos un ordenamiento de sprites de arriba hacia 
        //abajo, y de izquierda a derecha. Con esto garantizamos que se respete, para la construcción,
        //de las animaciones, la secuencia de orientaciones "E", "SE", "S", "SW", "W", "NW", "N", "NE", 
        //indicada en el array DIRECTIONS. Desde ya, el buen funcionamiento de esto depende de que 
        //se cumpla la estructura esta en todo spritesheet que se importe como personaje. Garantizamos,
        //tambien, que los frames de cada dirección respeten su secuencia temporal. Sin este 
        //ordenamiento, no podriamos garantizar que las animaciones se generen con los frames correctos.
        Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(spriteSheetPath).OfType<Sprite>()
            .OrderByDescending(spr => spr.rect.y).ThenBy(spr => spr.rect.x).ToArray();

        //calculamos la cantidad de sprites que debiera de tener la textura/spritesheet para ser considerada 
        //compatible con nuestro sistema (cantidad de frames en cada direccion * cantidad de direcciones).
        int expectedSprites = FRAMES_PER_DIRECTION * DIRECTIONS_COUNT;

        //si la cantidad de sprites que calculamos es diferente a la cantidad de elementos en nuestro arreglo 
        //de sprites, cortamos la ejecución del metodo. En nuestro arreglo de sprites guardamos la cantidad
        //de sprites de la textura con la cual estamos queriendo armar la animación. Si dicha textura no
        //cumple con la condicion planteada en "expectedSprites", la textura/spritesheet no nos sirve
        if (sprites.Length != expectedSprites)
        {
            Debug.LogWarning($"Cantidad de sprites inválida en {spriteSheetPath}. " +
                $"Se esperaban {expectedSprites} sprites y se encontraron {sprites.Length}.");

            return;
        }

        //obtenemos el nombre del archivo que se encuentra en el path indicado
        string fileName = Path.GetFileNameWithoutExtension(spriteSheetPath);

        //si termina con el sufijo _loop, es porque la animacion debe loopear (no es casesensitive)
        bool loop = fileName.EndsWith(LOOP_SUFFIX, StringComparison.OrdinalIgnoreCase);

        //con esto obtenemos el path relativo. Lo que sucede aca es que obtenemos el path del 
        //spritesheet y, a este path, le sustraemos el contenido de SPRITES_FOLDER, en este
        //caso Assets/Art/Sprites/Characters/. Pasaria de quedar, por ejemplo
        //Assets/Art/Sprites/Characters/Survivor/Walk.png a quedar como relative path
        //Survivor/Walk.png
        //En este caso no hacemos uso del texto de SPRITES_FOLDER, solamente estamos
        //utilizando la longitud de su texto. Dicha longitud nos permite indicar
        //que parte debe ser incluida en el relative path, y que parte no (desde donde tenemos
        //que dejar intacto el texto, a partir de qué indice guardamos los caracteres 
        //restantes en relative path)
        string relativePath = spriteSheetPath.Substring(SPRITES_FOLDER.Length);

        //Con Path.GetDirectoryName podemos obtener la ruta de la carpeta de un archivo, excluyendo 
        //el nombre de dicho archivo. El ? periote preguntar si no es null la operatoria de adquirir
        //el nombre buscado. En caso de tener exito se reemplaza la barra invertida (figura dos veces
        //la barra invertida pero se toma como una única barra invertida, tiene que estar dos veces
        //ya que si está una vez el compilador lo entiende como caracter de escape, mientras que si
        //aparece barra invertida dos veces, el compilador entiende que estamos queriendo hacer uso de
        //una sola barra invertida) por la barra común. Debemos asegurarnos de mantener como convención
        //la barra común / y no la invertida, ya que esta opera como caracter de escape. Esto es una 
        //medida preventira en tanto Path.GetDirectoryName puede llegar a retornar el path con barra
        //invertida. En caso de que retorne el path con barra invertida, nos aseguramos de que esta
        //cambie por la barra comun
        string relativeFolder = Path.GetDirectoryName(relativePath) ?.Replace('\\', '/');

        //Si el path relative folder es null, significa que no esta dentro de una carpeta, por lo cual 
        //hay error y retornamos
        if (string.IsNullOrEmpty(relativeFolder))
        {
            Debug.LogWarning($"El spritesheet debe estar dentro de una carpeta de personaje: {spriteSheetPath}");
            return;
        }

        //La primera subcarpeta determina el personaje. Por ejemplo, si tenemos la ruta relativa
        //"Player/Pistol", la subcarpeta Player, que es la primera, determina el personaje al que
        //pertenece la animación. De esta manera, se toma como punto de división la /, y pasan 
        //a existir dos strings, a los cuales les corresponde, a cada uno, un número de índice.
        //Como siempre, 0 corresponde al primer elemento, y en este caso es el primer elemento al
        //que buscamos. Cuando hacemos uso del método Split, obtenemos un arreglo en el cual
        //se encuentran todos los strings que se originan a partir de la separación. Como criterio
        //de separación se utiliza el caracter indicado. De esta manera, lo que hacemos es 
        //acceder al índice 0 del arreglo retornado por el método Split.
        string characterName = relativeFolder.Split('/')[0];

        // Carpeta donde se guardará el Animator Controller. Creamos el nombre de la ruta
        //a partir del nombre que obtuvimos.
        string characterAnimationFolder = $"{ANIMATIONS_FOLDER}{characterName}";

        //Replicamos toda la estructura de carpetas para las animaciones. Cada spritesheet/textura
        //es una unica animacion en distintas dirección. Lo que hacemos aca es crear el nombre
        //de la carpeta para todas las animaciones del spritesheet (8 animaciones, en tanto hay
        //8 direcciones).
        string animationFolder = $"{ANIMATIONS_FOLDER}{relativeFolder}/{fileName}";

        string stateName = GetAnimationStateName(fileName);
        if (stateName == null)
            return;

        //Creamos toda la estructura de carpetas, desde el nombre del personaje, hasta la carpeta en 
        //la cual se guardan todas las animaciones del spritesheet/textura, siguiendo la estructura
        //jerárquica de carpetas necesaria.
        CreateFolders(animationFolder);

        //Creamos un string que contiene el path donde se encuentra el animator, o donde debe 
        //este crearse, en caso de no existir.
        string controllerPath = $"{characterAnimationFolder}/{characterName}.controller";

        // Creamos o recuperamos el Animator Controller del personaje.
        AnimatorController controller = GetOrCreateController(controllerPath);

        for (int i = 0; i < DIRECTIONS.Length; i++)
        {
            Sprite[] frames = sprites.Skip(i * FRAMES_PER_DIRECTION)
                .Take(FRAMES_PER_DIRECTION).ToArray();

            //Creamos el nombre de los frames mediante el nombre de la texutura, y la direccion
            //(norte, sur, este, oeste, etcetera).
            string animationName = $"{stateName}{DIRECTIONS[i]}";

            //Creamos el nombre del path de la animacion, el cual se compone de la carpeta 
            //de la animación, el nombre recien creado, y la extensión .anim.
            string animationPath = $"{animationFolder}/{animationName}.anim";

            //Creamos la animacion si esta no existe, en caso contrario, la actualizamos.
            AnimationClip clip = CreateOrUpdateAnimation(frames,
                animationName, animationPath, loop);

            //En caso de que no exista, agregamos la nueva animación al animator controller.
            //En caso de que la animación si exista, la actualizamos.
            AddOrUpdateState(controller, clip);
        }

        //con esto le indicamos a Unity que el Animator Controller fue modificado y 
        //tiene cambios pendientes de guardar
        EditorUtility.SetDirty(controller);

        //Guarda los cambios en disco en caso de que el asset este marcado como Dirty
        AssetDatabase.SaveAssetIfDirty(controller);
    }

    private static void CreateFolders(string fullPath)
    {
        //cambiamos la barra invertida por la normal, con fines de evitar errores.
        string normalizedPath = fullPath.Replace('\\', '/');

        //creamos un arreglo mediante el método split. Con ello obtenemos un arreglo
        //que contendra dentro suyo el nombre de cada una de las carpetas que componen
        //a la ruta.
        string[] folders = normalizedPath.Split('/');

        //establecemos a la carpeta de índice 0 como el path inicial.
        string currentPath = folders[0];

        for (int i = 1; i < folders.Length; i++)
        {
            //Establecemos cual será el nextPath. Este es la carpeta inicial de la
            //ruta que nos interesa (currentPath), junto a la que sigue lógicamente, 
            //a saber, la carpeta que se supone tiene que estar adentro de la carpeta
            //indicada en currentPath.
            string nextPath = $"{currentPath}/{folders[i]}";

            //le damos a AssetDatabase un path. En caso de que dicho path no exista, 
            //significa que la carpeta que necesitamos no existe. Creamos entonces
            //la carpeta.
            if (!AssetDatabase.IsValidFolder(nextPath))
            {
                //guardamos dentro del currentPath (carpeta padre) a la nueva carpeta.
                //Esto sucede cuando la carpeta no existe.
                AssetDatabase.CreateFolder(currentPath, folders[i]);            
            }

            //el currentPath pasa a ser el que actualmente es nextPath. Esto lo hacemos
            //por si es necesario crear una nueva carpeta dentro de la ruta especificada.
            //De este modo podemos establecer la estructura de carpetas necesaria.
            currentPath = nextPath;
        }
    }

    private static AnimationClip CreateOrUpdateAnimation(Sprite[] frames, 
        string animationName, string animationPath, bool loop)
    {
        //intentamos cargar la animación haciendo uso del path para la animacion
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(animationPath);

        bool isNew = clip == null;

        //en caso de que no exista animacion en el path indicado, la creamos
        if (isNew)
            clip = new AnimationClip();

        clip.name = animationName;
        clip.frameRate = FPS;                

        //Creamos un array que tenga la misma cantidad de elementos que los frames de
        //nuestra animación (15 en este caso). ObjectReferenceKeyFrame almacena
        //2 datos: el momento de la animación en que se encuentra el frame (instante de
        //la animación, en formato de segundos), y el sprite que se muestra en dicho
        //momento
        ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[frames.Length];

        //creamos los elementos del array
        for (int i = 0; i < frames.Length; i++)
        {
            keys[i] = new ObjectReferenceKeyframe
            {
                //dividir el indice actual por la cantidad de FPS, nos da el
                //momento en que debe comenzar la animación
                time = (float)i / FPS,

                //frames, en tanto array de sprites, nos permite acceder a cada
                //uno de los sprites de la dirección (norte, sur, este, oeste, etc, 
                //que se está procesando)
                value = frames[i]
            };
        }

        //en esta linea indicamos que la animación procesada va a modificar un 
        //spriterenderer a lo largo del tiempo. Un animationClip puede animar
        //distintas propiedades de diferentes componentes (transform, spriterenderer, 
        //audiosource, etc). Aca estamos especificando que mo que se modificará 
        //es el spriterenderer y, especificamente, el sprite de este (ya que podriamos,
        //por ejemplo, modificar el color del spriterenderer)
        EditorCurveBinding binding = EditorCurveBinding.PPtrCurve("",
            typeof(SpriteRenderer), "m_Sprite");

        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

        // Configuramos el Loop Time de la animación.
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);

        settings.loopTime = loop;

        AnimationUtility.SetAnimationClipSettings(clip, settings);

        if (isNew)
        { 
            AssetDatabase.CreateAsset(clip, animationPath);
            return clip;
        }        
        
        EditorUtility.SetDirty(clip);
        AssetDatabase.SaveAssetIfDirty(clip);        

        return clip;
    }

    private static AnimatorController GetOrCreateController(string controllerPath)
    {
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);

        if (controller == null)
        {
            controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        }

        return controller;
    }

    private static void AddOrUpdateState(AnimatorController controller, AnimationClip clip)
    {
        AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;

        AnimatorState state = stateMachine.states.FirstOrDefault(s => s.state.name == clip.name).state;

        if (state == null)        
            state = stateMachine.AddState(clip.name);
        
        state.motion = clip;

        if (clip.name.Contains("Range"))
            state.speed = RANGE_ANIMATION_SPEED;

        EditorUtility.SetDirty(state);
        EditorUtility.SetDirty(stateMachine);
    }

    private static string GetAnimationStateName(string fileName)
    {
        if (fileName.EndsWith(LOOP_SUFFIX, StringComparison.OrdinalIgnoreCase))
            fileName = fileName.Substring(0, fileName.Length - LOOP_SUFFIX.Length);

        string name = fileName.Replace("_", "");

        if (!Regex.IsMatch(name, @"^[A-Z][a-zA-Z0-9]*\z") ||
            name == "None" || name == "End" || name == "AnimationStateType")
        {
            Debug.LogWarning($"Nombre de animación inválido o reservado: {fileName}");
            return null;
        }

        return name;
    }

    private static void GenerateAnimationEnum()
    {
        if (!Directory.Exists(SPRITES_FOLDER))
            return;

        SortedSet<string> names = new SortedSet<string>(StringComparer.Ordinal);

        foreach (string folder in Directory.EnumerateDirectories(SPRITES_FOLDER))
        {
            foreach (string path in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories))
            {
                if (!path.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                    continue;

                string name = GetAnimationStateName(Path.GetFileNameWithoutExtension(path));

                if (name != null)
                    names.Add(name);
            }
        }

        const string header = "// Generado automáticamente por SpriteAnimationGenerator.";
        string previous = File.Exists(ENUM_PATH) ? File.ReadAllText(ENUM_PATH) : null;

        Dictionary<string, int> values = new Dictionary<string, int> { { "None", 0 } };

        if (previous != null)
        {
            if (!previous.StartsWith(header, StringComparison.Ordinal))
            {
                Debug.LogError($"Ya existe un archivo ajeno al generador en {ENUM_PATH}.");
                return;
            }

            foreach (Match match in Regex.Matches(previous, @"(\w+)\s*=\s*(\d+)"))
            {
                string name = match.Groups[1].Value;

                if (name != "End")
                    values[name] = int.Parse(match.Groups[2].Value);
            }
        }

        int nextValue = values.Values.Max() + 1;

        foreach (string name in names)
        {
            if (!values.ContainsKey(name))
                values.Add(name, nextValue++);
        }

        StringBuilder builder = new StringBuilder();
        builder.AppendLine(header);
        builder.AppendLine("namespace Game.Core");
        builder.AppendLine("{");
        builder.AppendLine("    public enum AnimationStateType");
        builder.AppendLine("    {");

        foreach (var entry in values.OrderBy(entry => entry.Value))
            builder.AppendLine($"        {entry.Key} = {entry.Value},");

        builder.AppendLine($"        End = {nextValue}");
        builder.AppendLine("    }");
        builder.AppendLine("}");

        string content = builder.ToString();

        if (content == previous)
            return;

        CreateFolders(Path.GetDirectoryName(ENUM_PATH));
        File.WriteAllText(ENUM_PATH, content);
        AssetDatabase.ImportAsset(ENUM_PATH);
    }
}
