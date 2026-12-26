using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

public class SpriteSheetImporter : AssetPostprocessor
{
    private const int PPI = 32;

    private const int CELL_WIDTH = 128;
    private const int CELL_HEIGHT = 128;

    private const string TARGET_FOLDER = "Assets/Art/Sprites/Characters/";

    //OnPreprocessTexture es un método de AssetPostprocessor.
    //Se ejecuta antes de comenzar la importación del archivo que se está
    //intentanto importar a unity (mediante acción de arrastrar el archivo a 
    //Unity por ejemplo)

    private void OnPreprocessTexture()
    {
        //En un primer momento lo que hacemos es agarrar el SPRITESHEET de la ruta correspondiente

        if (!assetPath.StartsWith(TARGET_FOLDER))
            return;

        if (!assetPath.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
            return;

        //obtemeos ancho y alto del PNG
        GetPNGSize(out int width, out int height);

        //Si los valores obtenidos no son múltiplos de los valores que buscamos, hacemos return
        if (width % CELL_WIDTH != 0 || height % CELL_HEIGHT != 0)
        {
            Debug.LogWarning($"Dimensiones de grilla inválidas: {assetPath}");
            return;
        }

        //cada vez que importamos a unity un recurso, a este se le asigna un importador. 
        //Como el método OnPreprocessTexture esta vinculado a la importación de texturas, 
        //sabemos que el importador va a ser un texture importer, por lo cual podemos castearlo
        //con seguridad
        TextureImporter importer = (TextureImporter)assetImporter;

        //Configuramos las características de importación (son las que se hacen sino mediante inspector)
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.filterMode = FilterMode.Point;
        //mipmap desactiva la generación de versiones de menor resolución, utilizadas cuando la textura se visualiza a menor escala
        importer.mipmapEnabled = false;
        //evita que unity redimensione imágenes cuyas dimensiones no sean potencias de 2
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.spritePixelsPerUnit = PPI;

        // SpriteDataProviderFactories es una clase de Unity que permite obtener
        // proveedores de datos para acceder y modificar la información de los sprites
        // desde código.
        // Esta fábrica nos permite obtener el proveedor de datos asociado a la textura
        // que estamos importando, con el fin de modificar sus sprites (los sprites que conforman al
        // spritesheet al que hace referencia el path).
        //Un proveedor de datos es, en este contexto, un objeto que nos permite consultar y modificar la
        //información de los sprites de una textura: sus nombres, rectángulos, pivotes, identificadores, etc.
        //No permite modificar pixeles
        SpriteDataProviderFactories factory = new SpriteDataProviderFactories();
        factory.Init();

        //A partir de aca dejamos de usar el spritesheet en su totalidad y comenzamos a trabajar con cada SPRITE o cada FRAME del spritesheet.

        //Hacemos uso de la fabrica para obtener el proveedor de datos que corresponde al elemento que se esta por importar.
        //Mediante este proveedor de datos que obtenemos gracias al importador, podemos consultar y modificar la información del 
        //cada sprite que compone el spritesheet (no el spritesheet en su totalidad)

        //IMPORTANTE: esto lo hace de manera automática Unity. Debe ser hecho de manera manual ya que estamos indicando
        //como deben acontecer las importaciones de estos archivos y muchas acciones cuentan como reimportaciones.
        //Cambiar con un programa externo algo de la apariencia de un sprite, por ejemplo, cuenta como una reimportación
        //(modificar con aseprite por ejemplo). Si no comprobamos si existe registro de importaciones anteriores,
        //con fines de conservar nombre e ID correspondientes, un simple cambio sobre un sprite podría romper las referencias
        //en todas partes donde se haga uso del sprite (animaciones por ejemplo).

        //A este provider lo utilizaremos para obtener los SpriteRect almacenados por Unity durante una importación anterior.
        //Buscamos con esto saber si ya se importó previamente el spritesheet y si lo que sucede es una reimportación.
        ISpriteEditorDataProvider provider = factory.GetSpriteEditorDataProviderFromObject(importer);

        //inicializacion del proveedor de datos
        provider.InitSpriteEditorDataProvider();

        //Con GetSpriteRects() obtenemos la información de los SpriteRect actualmente registrados para el spritesheet a importar
        //(en caso de que exista dicha información). En caso de que hayamos importado previamente el spritesheet que estamos queriendo
        //importar (acto de reimportación), con GetSpriteRects obtendremos definiciones de los sprites cuyos nombres e identificadores
        //podemos reutilizar. A estos los necesitamos para pasarle a la nueva importación el nombre y el identificador (spriteID)
        //de cada sprite. Tenemos unos spriterects anteriores. Los nuevos reemplazaran a los anteriores y, para que no se rompan las
        //referencias, que si se rompen pueden romper, por ejemplo, animaciones, hacemos este proceso de dar a cada elemento ingresante
        //el nombre y el ID que le correspondía a aquellos elementos que antes ocupaban su lugar
        SpriteRect[] previousSprites = provider.GetSpriteRects();
        List<SpriteRect> sprites = new List<SpriteRect>();

        string fileName = Path.GetFileNameWithoutExtension(assetPath);

        int index = 0;

        //Y =>  comienza con posicion inicial en el primer frame del spritesheet. Para posicionarse toma
        //la altura del spritesheet (height) y le resta la altura de la celda. Mientras que Y >= 0, hacemos las
        //operaciones, y luego a Y le restamos la altura de la celda en cuestión. Esto se repite hasta que deja de
        //cumplirse la condición Y >= 0.

        //X => la X comienza en 0, ya que eso es el borde izquierdo del spritesheet. Mientras que el valor de X
        //sea menor al ancho del spritesheet (width), se realiza la operatoria, y luego sumamos a X el ancho de la celda.

        for (int y = height - CELL_HEIGHT; y >= 0; y -= CELL_HEIGHT)
        {
            for (int x = 0; x < width; x += CELL_WIDTH)
            {
                //Creamos un rectangulo que va a comenzar en una posición (x,y), y se va a extender hasta (CELL_WIDTH, CELL_HEIGHT).
                Rect rect = new Rect(x, y, CELL_WIDTH, CELL_HEIGHT);

                // El SpriteRect contiene información del sprite: nombre, ID,
                // rect (posición y dimensiones dentro del spritesheet),
                // alineación del pivote, pivot y border (márgenes utilizados).

                // En previous buscamos almacenar el SpriteRect correspondiente a una
                // importación anterior, cuyo rectángulo coincida en posición y dimensiones
                // con el que acabamos de crear.

                // Si el spritesheet que estamos importando fue importado previamente,
                // recuperamos la información registrada del sprite correspondiente,
                // con el fin de reutilizar su nombre y su identificador (spriteID).

                // Con esta metodología buscamos preservar la identidad de los sprites
                // y evitar que se rompan las referencias existentes.

                // FirstOrDefault() es un método de LINQ que devuelve el primer elemento de una 
                // colección que cumple una determinada condición. En este caso, recorre el arreglo
                // previousSprites hasta encontrar el primer SpriteRect cuyo rect coincida con el
                // rectángulo buscado. Si no encuentra ninguno, devuelve el valor por defecto del
                // tipo de dato, que para SpriteRect es null.
                SpriteRect previous = previousSprites.FirstOrDefault(s => s.rect == rect);

                // Creamos y configuramos el nuevo SpriteRect.
                // Si existe un SpriteRect previo, reutilizamos su nombre y su ID.
                // De lo contrario, generamos un nuevo nombre y un nuevo ID.
                // En ambos casos, configuramos el rectángulo, la alineación
                // y el pivote.
                SpriteRect sprite = new SpriteRect
                {
                    // fileName es literalmente el nombre del archivo PNG sin su extensión. Con
                    // index:D3, creamos para cada sprite un número de índice (000, 001, 002, etc).
                    // Cuando se despliega en el inspector un sprite sheet, podemos ver los sprites
                    // con los cuales se compone. Si tenemos un spritesheet que se llama Walk, con
                    // esta metodología tendremos "Walk_000", "Walk_001", "Walk_002", etcétera.
                    // El index es un número entero. Mediante D3 establecemos que tenga un mínimo
                    // de tres dígitos, rellenando con ceros a la izquierda cuando sea necesario.
                    name = previous != null ? previous.name : $"{fileName}_{index:D3}",

                    spriteID = previous != null ? previous.spriteID : GUID.Generate(),

                    rect = rect, alignment = SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f)
                };

                sprites.Add(sprite);
                index++;
            }
        }

        //indicamos al provider que utilice los SpriteRect que acabamos de crear como las nuevas 
        //definiciones de los spritesheet.
        provider.SetSpriteRects(sprites.ToArray());

        //ISpriteNameFileIdDataProvider es una interfaz de Unity que permite consultar y modificar las
        //asociaciones entre los nombres de los sprites y sus identificadores.
        //Mediante GetDataProvider() obtenemos el proveedor de datos específico a partir del provider
        //con el que venimos trabajando.

        //Necesitamos hacer uso de esto ya que SetSpriteRects() establece las definiciones de los sprites,
        //pero Unity también necesita mantener un registro de las asociaciones entre sus nombres e
        //identificadores.Este proveedor específico nos permite actualizar ese registro para que coincida
        //con los nuevos SpriteRect que acabamos de generar.
        ISpriteNameFileIdDataProvider idProvider = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();

        //En esta línea recorremos la lista "sprites". Por cada elemento creamos un objeto que contiene dentro
        //suyo la asociación que buscamos entre el nombre y el identificador de cada sprite.
        //Por últimno convertimos el conjunto de todos los resultados en una lista.
        //Con SetNameFileIdPairs establecemos la lista de asociaciones que necesita Unity, dentro del proveedor
        idProvider.SetNameFileIdPairs(sprites.Select(s => new SpriteNameFileIdPair(s.name, s.spriteID)).ToList());

        //Con esta línea aplicamos al importador todos los cambios que realizamos mediante el proveedor de
        //datos, a saber: las nuevas definiciones de los SpriteRect, las asociaciones entre nombres e identificadores.
        provider.Apply();
    }

    private void GetPNGSize(out int width, out int height)
    {
        //el using asegura que el archivo abierto para lectura se cierre al salir 
        //de scope la variable. Si no se cierra, el archivo sigue ocupando recursos,
        //puede impedirse que otros procesos lo modifiquen o eliminen y, si se
        //acumulan muchos archivos abiertos, se pueden provocar errores.

        //BinaryReader necesita un objeto de tipo stream para construirse.
        //File.OpenRead(assetPath) abre el archivo indicado en la ruta y devuelve
        //un FileStream : Stream. Mediante este stream BinaryReader puede acceder 
        //a los bytes del archivo que se encuentra en la ruta indicada

        //En nuestro caso estamos trabajando con un PNG. Queremos acceder a los bytes
        //del PNG en función en tanto estos almacenan información sobre la imagen, tales
        //como ancho y alto. Al acceder a estos bytes podemos obtener las dimensiones
        //del PNG sin necesidad de cargar la imagen completa en memoria. Sino habria que 
        //cargar la imagen para poder acceder al ancho y alto, por ejemplo asi:
        
        //byte[] bytes = File.ReadAllBytes(assetPath);
        //
        //Texture2D texture = new Texture2D(2, 2);
        //texture.LoadImage(bytes);
        //
        //int width = texture.width;
        //int height = texture.height;

        using BinaryReader reader = new BinaryReader(File.OpenRead(assetPath));

        //En esta línea movemos el cursor de lectura a la posición (índice) 16, por 
        //lo que estaríamos en el decimoséptimo byte. No es casualidad el desplazamiento
        //hacia la posición 16. El formato PNG tiene una estructura estandarizada, a saber:

        //Posición(bytes)    Contenido
        //0–7 Firma que identifica al PNG
        //8–11    Longitud del bloque IHDR
        //12–15   Identificador del bloque IHDR
        //16–19   Ancho de la imagen
        //20–23   Alto de la imagen
        //
        //Nos posicionamos en el byte 16 porque es donde comienza la información correspondiente
        //al ancho de la imagen. Leemos desde 16 hasta el final.
        reader.BaseStream.Position = 16;

        //leemos los bytes 16,17,18,19. Tras la lectura obtenemos el valor reconstruido en
        //formato int y el cursor queda en la posición 20
        width = ReadBigEndianInt32(reader);

        //leemos los bytes 20,21,22,23. Tras la lectura obtenemos el valor reconstruido en
        //formato int y el cursor queda en la posición 24
        height = ReadBigEndianInt32(reader);
    }

    //El ancho y el alto de un PNG se almacenan utilizando 4 bytes cada uno, en formato
    //Big Endian: el byte más significativo se encuentra primero. El método lee los 4 bytes y
    //los combina para formar un único int:
    //reader.ReadByte: lee un byte y avanza el cursor un byte.
    //<<: desplaza los bits hacia la izquierda
    //| operador OR a nivel de bits, que permite combinar los bytes.

    // Para reconstruir un int de 32 bits a partir de cuatro bytes
    // almacenados en formato Big Endian, desplazamos los bits del
    // primer byte 24 posiciones hacia la izquierda, los del segundo
    // 16, los del tercero 8 y los del cuarto no los desplazamos.
    // Finalmente, combinamos los 4 mediante el operador OR.

    //Leemos e interpretamos los 4 bytes respetando el orden del formato
    //Big Endian. Mediante el desplazamiento y la combinación de sus bits, reconstruimos
    //el int que representan.

    //Lee 4 bytes ordenados según indica el formato big endian y, mediante desplazamiento
    //de bits, reconstruye el valor en formato int32
    private int ReadBigEndianInt32(BinaryReader reader)
    {
        return (reader.ReadByte() << 24) |
               (reader.ReadByte() << 16) |
               (reader.ReadByte() << 8) |
                reader.ReadByte();
    }
}