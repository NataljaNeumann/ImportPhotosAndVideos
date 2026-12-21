[English](#en) · [Français](#fr) · [Español](#es) · [Português (Brasil)](#pt-br) · [Deutsch](#de) · [简体中文](#zh-hans) · [日本語](#ja) · [한국어](#ko)

<a name="en"></a>

# Import Photos and Videos

Copy photos and videos from a phone, memory card, USB stick, or external drive to a folder on your Windows PC.
The app can organize your files by date, keep your original folders, and skip files you have already imported.

**Your originals stay on the source device.** The option to delete them after import is disabled in this version.

## Your first import

1. **Open the app.** If you need to install it, go to [Releases](https://github.com/NataljaNeumann/ImportPhotosAndVideos/releases) and look for the file named `ImportPhotosAndVideos_Setup_v…exe`. Run it and follow the instructions. When the app asks you to choose a language, select your preferred language.
2. **Connect your device.** For a phone, unlock it and allow access to photos and files. If the phone asks what to do with the USB connection, choose **File transfer**. For a memory card, insert it into a card reader.
3. **Choose the destination folder.** The app suggests your **Pictures** folder the first time. Click **…** to choose another folder, such as `Pictures\Family photos`.
4. **Select the source device** from the list. The app scans the device for supported media, so you do not need to select each folder or file.
5. **Choose how to organize your files.** If you are unsure, start with **Create subfolders for year of media files** and leave the three skip options selected.
6. **Click Start.** Keep the device connected until the app reports how many files it imported. Open your destination folder in File Explorer to see the results.

The app remembers your destination and import options.
Each destination can have its own folder layout, so check the selected layout when you switch folders.

## Where will my files go?

Suppose you took a photo on **March 15, 2020**, stored it in `DCIM\Camera`, and imported it on **December 21, 2026**.
The table shows where to look inside your chosen destination folder.

| Placement option | Where to find the photo |
| --- | --- |
| Directly in specified destination folder | In the destination folder itself |
| Create original subfolder | `DCIM\Camera` |
| Create a subfolder for today | `2026-12-21` |
| Create subfolders for dates of media files | `2020-03-15` |
| Create subfolders for year and month of media files | `2020-03` |
| Create subfolders for year of media files | `2020` |

With **Create original subfolder**, the app leaves out the drive letter or the phone's top-level storage name, such as **Internal storage** or **SD card**.

### How names and dates are chosen

The app looks for a date in the original file name first, then checks the recording information inside the file.
If neither provides a date, it uses the dates reported by the device or the file's last modification date.
For example, `20200315163627.jpg` becomes `2020-03-15 163627.jpg`.

If the app cannot find a date, it keeps the original name and puts the file directly in the destination folder, even when you chose a date-based layout.
If you chose **Create original subfolder**, it keeps the original folder instead.

The app keeps related files from the same source folder together.
For example, `IMG_1234.JPG` and `IMG_1234.CR2` get the same base name and use the date of the main photo.
If a name is already taken and the file needs to be copied, the app adds `(2)`, `(3)`, and so on to avoid overwriting existing files.

## Which files will the app skip?

For routine imports, leave all three skip options selected.
The app keeps a separate import history in each destination folder.

| Option | What it does |
| --- | --- |
| **Skip imported media files, if still present** | Skips a previously imported file if it is still at the expected location. |
| **Skip imported media files, even if deleted** | Skips a previously imported file if it is missing from the expected location. This keeps photos you deliberately deleted from coming back. |
| **Skip duplicate files** | Checks the proposed destination even when there is no import history. It compares file size and modification time, plus the original name when known. |

The duplicate check works across different devices and folders.
It does not compare the contents of the files.
If two different photos might have the same name, size, and modification time, clear **Skip duplicate files** before importing.

**To restore a photo you accidentally deleted from your PC**, reconnect the device that still holds the original, choose the same destination and layout, and clear the checkbox for **Skip imported media files, even if deleted**.
Keep **Skip imported media files, if still present** selected and click **Start**.
This can also bring back other missing files from that device.

If you moved or renamed files yourself, or changed the folder layout, the app may no longer find them at the expected location.

## Progress and interruptions

The moving bar means the app is preparing the import, scanning folders, copying files in short bursts, or cleaning up.
After more than ten seconds of copying from one folder, the bar shows the percentage completed for **that folder**.
The title bar also shows the number of files imported so far.

To stop an import, click **Stop** and wait for the app to finish cleaning up.
Files already imported stay in the destination.
To continue later, select the same device, destination, and layout, keep the skip options selected, and click **Start** again.
An interrupted file is copied again from the beginning.

## Optional recovery information

The option **Add some information for recovering from single block failures in destination folder** creates extra recovery data alongside your media.
It uses additional disk space and can make imports take longer.
You can leave it off for everyday imports.
Keep a separate backup of important photos and videos.

You may see the following items if you show hidden files in File Explorer.

- `ImportedPhotosAndVideos.xml` records which files you have imported.
- `ImportPhotosAndVideosFolderSettings.xml` remembers the folder layout for this destination.
- `RestoreInfo` contains recovery files when you enable the recovery option.

Leave these items in place to keep the corresponding information.

## Troubleshooting

- **My phone appears, but the app finds no files or folders.** Unlock the phone, allow file access, and select **File transfer** on the phone. Then start the import again.
- **My external drive is missing from the source list.** A drive containing the destination folder is excluded from the list. Choose a destination on another drive.
- **The app imported zero files.** Check the selected device and the skip options. All supported files may already have been imported.
- **The connection was lost.** Reconnect the device, unlock it if necessary, and start the import again. Files that finished copying are already in the destination.
- **I cannot find a photo in the expected year.** Check the original file name for a date, then look in the destination folder itself for files with no usable date.

---

<a name="fr"></a>

# Importer des photos et des vidéos

[English](#en) · [Français](#fr) · [Español](#es) · [Português (Brasil)](#pt-br) · [Deutsch](#de) · [简体中文](#zh-hans) · [日本語](#ja) · [한국어](#ko)

Vous pouvez copier vos photos et vidéos depuis un téléphone, une carte mémoire, une clé USB ou un disque externe vers un dossier de votre PC Windows.
L’application peut les classer par date, conserver vos dossiers d’origine et ignorer les fichiers déjà importés.

**Les originaux restent sur votre appareil.** Dans cette version, la suppression des originaux après l’importation est désactivée.

## Votre première importation

1. **Ouvrez l’application.** Pour l’installer, téléchargez `ImportPhotosAndVideos_Setup_v…exe` sur la [page des versions](https://github.com/NataljaNeumann/ImportPhotosAndVideos/releases), exécutez le fichier et suivez les instructions. Si l’application vous invite à choisir une langue, sélectionnez celle que vous préférez.
2. **Connectez votre appareil.** Déverrouillez votre téléphone et autorisez l’accès aux photos et aux fichiers. Si le téléphone vous demande de choisir un mode USB, sélectionnez **Transfert de fichiers**. Si vous utilisez une carte mémoire, insérez-la dans un lecteur de cartes.
3. **Choisissez le dossier de destination.** Par défaut, l’application propose votre dossier **Images**. Cliquez sur **…** pour choisir un autre dossier, par exemple `Images\Photos de famille`.
4. **Sélectionnez le périphérique source** dans la liste. L’application recherche les fichiers compatibles sur l’appareil. Vous n’avez pas besoin de les sélectionner un par un.
5. **Choisissez le mode de classement.** En cas de doute, sélectionnez **Créer des sous-dossiers par année** et laissez cochées les trois options qui commencent par « Ignorer ».
6. **Cliquez sur « Démarrer ».** Laissez l’appareil connecté jusqu’à ce que le nombre de fichiers importés s’affiche. Ouvrez ensuite le dossier de destination dans l’Explorateur de fichiers.

L’application mémorise la destination et vos options d’importation.
Chaque dossier de destination peut avoir son propre mode de classement. Pensez à le vérifier lorsque vous changez de dossier.

## Où trouver vos fichiers ?

Prenons l’exemple d’une photo prise le **15 mars 2020**, enregistrée dans `DCIM\Camera` et importée le **21 décembre 2026**.
Voici où la trouver dans le dossier de destination.

| Mode de classement | Emplacement de la photo |
| --- | --- |
| Directement dans le dossier de destination spécifié | Dans le dossier de destination lui-même |
| Créer un sous-dossier original | `DCIM\Camera` |
| Créer un sous-dossier pour la date du jour | `2026-12-21` |
| Créer des sous-dossiers par date | `2020-03-15` |
| Créer des sous-dossiers par année et par mois | `2020-03` |
| Créer des sous-dossiers par année | `2020` |

Avec l’option **Créer un sous-dossier original**, l’application omet la lettre du lecteur ou le nom du support de stockage du téléphone, par exemple **Stockage interne** ou **Carte SD**.

### Comment les noms et les dates sont-ils choisis ?

L’application cherche d’abord une date dans le nom d’origine du fichier, puis dans les informations de prise de vue enregistrées dans le fichier.
À défaut, elle utilise les dates fournies par l’appareil ou la date de dernière modification du fichier.
Par exemple, `20200315163627.jpg` devient `2020-03-15 163627.jpg`.

Si aucune date n’est disponible, le fichier conserve son nom d’origine et est placé directement dans le dossier de destination, même avec un classement par date.
Si vous avez choisi de conserver les sous-dossiers d’origine, le fichier reste dans le sous-dossier correspondant.

Les fichiers associés d’un même dossier source restent ensemble.
Par exemple, `IMG_1234.JPG` et `IMG_1234.CR2` reçoivent le même nom de base et sont classés selon la date de la photo principale.
Si le nom est déjà pris et que le fichier doit être copié, l’application ajoute `(2)`, `(3)`, etc. pour préserver les fichiers existants.

## Quels fichiers seront ignorés ?

Pour vos importations habituelles, vous pouvez laisser les trois options cochées.
Chaque dossier de destination possède son propre historique d’importation.

| Option | Effet |
| --- | --- |
| **Ignorer les fichiers multimédias importés s'ils sont toujours présents** | Le fichier est ignoré si la copie précédente se trouve encore à l’emplacement prévu. |
| **Ignorer les fichiers multimédias importés, même s'ils ont été supprimés** | Le fichier est ignoré même si la copie précédente a disparu de l’emplacement prévu. Les photos supprimées volontairement ne réapparaissent donc pas. |
| **Ignorer les fichiers en doublon, indépendamment de l'existence d'informations sur leur importation** | Même sans historique, l’application vérifie le fichier à l’emplacement prévu. Elle compare la taille du fichier, la date et l’heure de sa dernière modification ainsi que son nom d’origine, s’il est connu. |

La recherche de doublons s’applique aussi aux fichiers provenant de dossiers ou d’appareils différents.
Elle ne compare pas le contenu des fichiers.
Si deux photos différentes risquent d’avoir les mêmes nom, taille, date et heure de modification, décochez **Ignorer les fichiers en doublon** avant l’importation.

**Pour récupérer une photo supprimée par erreur sur le PC**, reconnectez l’appareil qui contient l’original et choisissez la même destination et le même classement.
Décochez **Ignorer les fichiers multimédias importés, même s'ils ont été supprimés**.
Laissez cochée l’option **Ignorer les fichiers multimédias importés s'ils sont toujours présents**, puis cliquez sur **Démarrer**.
D’autres fichiers manquants de cet appareil pourront aussi être importés à nouveau.

Si vous avez déplacé ou renommé des fichiers ou changé de classement, l’application risque de ne plus les trouver à l’emplacement prévu.

## Progression et interruptions

La barre défile pendant la préparation, la recherche de fichiers, les transferts courts et le nettoyage des fichiers temporaires.
Après plus de dix secondes de copie cumulées dans un même dossier, elle indique la progression en pourcentage pour **ce dossier**.
La barre de titre affiche aussi le nombre de fichiers déjà importés.

Pour interrompre l’importation, cliquez sur **Arrêter** et attendez la fin du nettoyage.
Les fichiers déjà importés restent dans le dossier de destination.
Pour reprendre plus tard, sélectionnez le même appareil, la même destination et le même classement, laissez les trois options « Ignorer » cochées et cliquez sur **Démarrer**.
Si la copie d’un fichier a été interrompue, elle recommence au début de ce fichier.

## Informations de récupération facultatives

L’option **Ajouter des informations permettant la récupération en cas de défaillance de blocs isolés dans le dossier de destination** enregistre des données supplémentaires à côté de vos fichiers.
Elle occupe de l’espace et peut ralentir l’importation.
Vous pouvez la laisser désactivée pour un usage courant.
Conservez une sauvegarde séparée de vos photos et vidéos importantes.

Si vous affichez les éléments masqués dans l’Explorateur de fichiers, vous pourrez voir les éléments suivants.

- `ImportedPhotosAndVideos.xml` contient l’historique des fichiers importés.
- `ImportPhotosAndVideosFolderSettings.xml` mémorise le classement choisi pour ce dossier.
- `RestoreInfo` contient les fichiers de récupération si vous avez activé cette option.

Pour conserver ces informations, veuillez laisser ces fichiers et ce dossier à leur emplacement d’origine.

## En cas de difficulté

- **Mon téléphone apparaît, mais aucun fichier ni dossier n’est détecté.** Déverrouillez le téléphone, autorisez l’accès aux fichiers et choisissez **Transfert de fichiers**. Relancez ensuite l’importation.
- **Mon disque externe ne figure pas dans la liste.** Le lecteur qui contient le dossier de destination est exclu des sources. Choisissez une destination sur un autre lecteur.
- **Aucun fichier n’a été importé.** Vérifiez le périphérique sélectionné et les options « Ignorer ». Tous les fichiers compatibles ont peut-être déjà été importés.
- **La connexion a été interrompue.** Reconnectez l’appareil, déverrouillez-le si nécessaire et relancez l’importation. Les fichiers dont la copie était terminée sont déjà dans le dossier de destination.
- **Je ne trouve pas une photo dans le dossier de l’année prévue.** Vérifiez si son nom d’origine contient une date. Si aucune date n’a pu être déterminée, cherchez la photo directement dans le dossier de destination.

---

<a name="es"></a>

# Importar fotos y vídeos

[English](#en) · [Français](#fr) · [Español](#es) · [Português (Brasil)](#pt-br) · [Deutsch](#de) · [简体中文](#zh-hans) · [日本語](#ja) · [한국어](#ko)

Puede copiar fotos y vídeos desde un teléfono, una tarjeta de memoria, una memoria USB o un disco externo a una carpeta de su equipo con Windows.
La aplicación puede organizar los archivos por fecha, conservar las carpetas originales y omitir los archivos que ya haya importado.

**Los originales se conservan en el dispositivo de origen.** En esta versión, la opción de eliminarlos después de la importación está desactivada.

## Su primera importación

1. **Abra la aplicación.** Si necesita instalarla, descargue `ImportPhotosAndVideos_Setup_v…exe` de la [página de versiones](https://github.com/NataljaNeumann/ImportPhotosAndVideos/releases), ejecute el archivo y siga las instrucciones. Si se le pide que elija un idioma, seleccione el que prefiera.
2. **Conecte el dispositivo.** Si utiliza un teléfono, desbloquéelo y permita el acceso a las fotos y los archivos. Si se le pregunta cómo desea utilizar la conexión USB, seleccione **Transferencia de archivos**. Si utiliza una tarjeta de memoria, insértela en un lector de tarjetas.
3. **Elija la carpeta de destino.** La primera vez, la aplicación le propone la carpeta **Imágenes**. Haga clic en **…** para elegir otra, por ejemplo, `Imágenes\Fotos familiares`.
4. **Seleccione el dispositivo de origen** en la lista. La aplicación busca los archivos compatibles en el dispositivo, por lo que no necesita seleccionar cada carpeta o archivo por separado.
5. **Elija cómo organizar los archivos.** Si tiene dudas, seleccione **Crear subcarpetas según el año de los archivos multimedia** y deje marcadas las tres opciones que empiezan por «Omitir».
6. **Haga clic en «Iniciar».** Mantenga el dispositivo conectado hasta que aparezca el número de archivos importados. Abra la carpeta de destino en el Explorador de archivos para ver el resultado.

La aplicación recuerda el destino y las opciones de importación.
Cada carpeta de destino puede tener su propia configuración. Cuando cambie de carpeta, compruebe cómo se organizarán los archivos.

## ¿Dónde se guardarán los archivos?

Supongamos que tomó una foto el **15 de marzo de 2020**, la guardó en `DCIM\Camera` y la importó el **21 de diciembre de 2026**.
La tabla indica dónde encontrarla dentro de la carpeta de destino.

| Opción de organización | Ubicación de la foto |
| --- | --- |
| Directamente en la carpeta de destino especificada | En la propia carpeta de destino |
| Crear una subcarpeta original | `DCIM\Camera` |
| Crear una subcarpeta para el día de hoy | `2026-12-21` |
| Crear subcarpetas según la fecha de los archivos multimedia | `2020-03-15` |
| Crear subcarpetas según el año y el mes de los archivos multimedia | `2020-03` |
| Crear subcarpetas según el año de los archivos multimedia | `2020` |

Con la opción **Crear una subcarpeta original**, la aplicación omite la letra de la unidad o el nombre del almacenamiento del teléfono, como **Almacenamiento interno** o **Tarjeta SD**.

### ¿Cómo se eligen el nombre y la fecha?

La aplicación busca primero una fecha en el nombre original del archivo y después en los datos de captura que contiene.
Si no encuentra ninguna, utiliza las fechas que proporciona el dispositivo o la fecha de última modificación del archivo.
Por ejemplo, `20200315163627.jpg` pasa a llamarse `2020-03-15 163627.jpg`.

Si no hay ninguna fecha disponible, la aplicación conserva el nombre original y guarda el archivo directamente en la carpeta de destino, incluso si ha elegido organizar los archivos por fecha.
Si ha elegido conservar las subcarpetas originales, lo guarda en la subcarpeta correspondiente.

La aplicación mantiene juntos los archivos relacionados de una misma carpeta de origen.
Por ejemplo, `IMG_1234.JPG` y `IMG_1234.CR2` reciben el mismo nombre base y se organizan según la fecha de la foto principal.
Si el nombre ya está en uso y hay que copiar el archivo, la aplicación añade `(2)`, `(3)`, etc., para evitar sobrescribir los archivos existentes.

## ¿Qué archivos se omiten?

Para las importaciones habituales, puede dejar marcadas las tres opciones.
La aplicación mantiene un historial de importación independiente en cada carpeta de destino.

| Opción | Efecto |
| --- | --- |
| **Omitir archivos multimedia ya importados, si aún están presentes** | Se omite el archivo si la copia anterior sigue en la ubicación prevista. |
| **Omitir archivos multimedia ya importados, incluso si han sido eliminados** | Se omite el archivo aunque la copia anterior ya no esté en la ubicación prevista. Así no vuelven a aparecer las fotos que eliminó a propósito. |
| **Omitir archivos duplicados, independientemente de si existe información sobre su importación o no** | Aunque no haya historial, se comprueba el archivo que ocupa la ubicación prevista. Se comparan el tamaño, la fecha y la hora de modificación y, si se conoce, el nombre original. |

La comprobación de duplicados también se aplica a archivos de distintas carpetas y dispositivos.
No se compara el contenido de los archivos.
Si dos fotos distintas pudieran coincidir en el nombre, el tamaño y la fecha y hora de modificación, desmarque **Omitir archivos duplicados** antes de importar.

**Para recuperar una foto que eliminó por error del equipo**, vuelva a conectar el dispositivo que contiene el original y elija el mismo destino y la misma forma de organización.
Desmarque **Omitir archivos multimedia ya importados, incluso si han sido eliminados**.
Deje marcada la opción **Omitir archivos multimedia ya importados, si aún están presentes** y haga clic en **Iniciar**.
También podrían volver a importarse otros archivos de ese dispositivo que falten en el destino.

Si ha movido o renombrado los archivos o ha cambiado la forma de organizarlos, es posible que la aplicación ya no los encuentre en la ubicación prevista.

## Progreso e interrupciones

La barra se desplaza mientras la aplicación prepara la importación, examina carpetas, realiza transferencias breves o elimina archivos temporales.
Cuando el tiempo acumulado de copia de una carpeta supera los diez segundos, la barra muestra el porcentaje completado de **esa carpeta**.
La barra de título también indica cuántos archivos se han importado.

Para detener la importación, haga clic en **Detener** y espere a que la aplicación termine de eliminar los archivos temporales.
Los archivos ya importados permanecen en el destino.
Para continuar más tarde, seleccione el mismo dispositivo, el mismo destino y la misma forma de organización, deje marcadas las tres opciones «Omitir» y haga clic en **Iniciar**.
El archivo cuya transferencia se interrumpió se copiará de nuevo desde el principio.

## Información de recuperación opcional

La opción **Añadir información para la recuperación ante fallos de bloques individuales en la carpeta de destino** guarda datos adicionales junto a los archivos multimedia.
Estos datos ocupan espacio y pueden alargar la importación.
Puede dejar esta opción desactivada para el uso habitual.
Guarde una copia de seguridad independiente de sus fotos y vídeos importantes.

Si activa la visualización de elementos ocultos en el Explorador de archivos, podrá ver los siguientes elementos.

- `ImportedPhotosAndVideos.xml` contiene el historial de archivos importados.
- `ImportPhotosAndVideosFolderSettings.xml` guarda la forma de organización elegida para esta carpeta.
- `RestoreInfo` contiene los archivos de recuperación si ha activado la opción correspondiente.

Deje estos elementos en su ubicación para conservar la información.

## Solución de problemas

- **Mi teléfono aparece en la lista, pero no se encuentran archivos ni carpetas.** Desbloquee el teléfono, permita el acceso a los archivos y seleccione **Transferencia de archivos**. Vuelva a iniciar la importación.
- **Mi disco externo no aparece en la lista de dispositivos de origen.** La unidad que contiene la carpeta de destino queda excluida de la lista. Elija un destino en otra unidad.
- **No se ha importado ningún archivo.** Compruebe el dispositivo seleccionado y las opciones «Omitir». Es posible que ya haya importado todos los archivos compatibles.
- **Se ha perdido la conexión.** Vuelva a conectar el dispositivo, desbloquéelo si es necesario y reinicie la importación. Los archivos que terminaron de copiarse ya están en el destino.
- **No encuentro una foto en la carpeta del año previsto.** Compruebe si el nombre original contiene una fecha. Si no se pudo determinar la fecha, busque la foto directamente en la carpeta de destino.

---

<a name="pt-br"></a>

# Importar fotos e vídeos

[English](#en) · [Français](#fr) · [Español](#es) · [Português (Brasil)](#pt-br) · [Deutsch](#de) · [简体中文](#zh-hans) · [日本語](#ja) · [한국어](#ko)

Você pode copiar fotos e vídeos de um celular, cartão de memória, pen drive ou disco externo para uma pasta do seu computador com Windows.
O aplicativo pode organizar os arquivos por data, manter a estrutura de pastas original e ignorar arquivos já importados.

**Os originais ficam no dispositivo de origem.** Nesta versão, a opção de excluí-los após a importação está desativada.

## Sua primeira importação

1. **Abra o aplicativo.** Se precisar instalá-lo, baixe o arquivo `ImportPhotosAndVideos_Setup_v…exe` na [página de versões](https://github.com/NataljaNeumann/ImportPhotosAndVideos/releases), execute-o e siga as instruções. Se o aplicativo solicitar a escolha de um idioma, selecione o de sua preferência.
2. **Conecte o dispositivo.** Se usar um celular, desbloqueie-o e permita o acesso às fotos e aos arquivos. Se o celular perguntar como deseja usar a conexão USB, escolha **Transferência de arquivos**. Se usar um cartão de memória, insira-o em um leitor de cartões.
3. **Escolha a pasta de destino.** Na primeira vez, o aplicativo sugere a pasta **Imagens**. Clique em **…** para escolher outra pasta, por exemplo, `Imagens\Fotos da família`.
4. **Selecione o dispositivo de origem** na lista. O aplicativo procura os arquivos compatíveis no dispositivo. Você não precisa selecionar cada pasta ou arquivo separadamente.
5. **Escolha como organizar os arquivos.** Se estiver em dúvida, selecione **Criar subpastas por ano dos arquivos de mídia** e mantenha marcadas as três opções que começam com “Ignorar”.
6. **Clique em Iniciar.** Mantenha o dispositivo conectado até que o aplicativo informe quantos arquivos foram importados. Abra a pasta de destino no Explorador de Arquivos para ver o resultado.

O aplicativo salva a pasta de destino e as opções de importação.
Cada pasta de destino pode ter uma forma de organização própria. Ao trocar de pasta, confira a opção selecionada.

## Onde ficam os arquivos?

Imagine que você tirou uma foto em **15 de março de 2020**, salvou a foto em `DCIM\Camera` e fez a importação em **21 de dezembro de 2026**.
Veja onde encontrar a foto dentro da pasta de destino.

| Opção de organização | Local da foto |
| --- | --- |
| Diretamente na pasta de destino especificada | Na própria pasta de destino |
| Criar subpasta original | `DCIM\Camera` |
| Criar uma subpasta para o dia de hoje | `2026-12-21` |
| Criar subpastas por data dos arquivos de mídia | `2020-03-15` |
| Criar subpastas por ano e mês dos arquivos de mídia | `2020-03` |
| Criar subpastas por ano dos arquivos de mídia | `2020` |

Com a opção **Criar subpasta original**, o aplicativo não inclui a letra da unidade nem o nome do armazenamento do celular, como **Armazenamento interno** ou **Cartão SD**.

### Como o aplicativo escolhe o nome e a data?

O aplicativo procura uma data primeiro no nome original do arquivo e depois nos dados de captura gravados no próprio arquivo.
Se não encontrar uma data, usa as datas fornecidas pelo dispositivo ou a data da última modificação do arquivo.
Por exemplo, `20200315163627.jpg` passa a se chamar `2020-03-15 163627.jpg`.

Se não houver uma data disponível, o aplicativo mantém o nome original e salva o arquivo diretamente na pasta de destino, mesmo que você tenha escolhido organizar os arquivos por data.
Se você optou por manter as subpastas originais, o arquivo fica na subpasta correspondente.

O aplicativo mantém juntos os arquivos relacionados que vêm da mesma pasta de origem.
Por exemplo, `IMG_1234.JPG` e `IMG_1234.CR2` recebem o mesmo nome antes da extensão e são organizados pela data da foto principal.
Se o nome já estiver em uso e o arquivo precisar ser copiado, o aplicativo acrescenta `(2)`, `(3)` e assim por diante para preservar os arquivos existentes.

## Quais arquivos o aplicativo ignora?

Para as importações do dia a dia, você pode manter as três opções marcadas.
Cada pasta de destino tem seu próprio histórico de importação.

| Opção | O que acontece |
| --- | --- |
| **Ignorar arquivos de mídia já importados, caso ainda estejam presentes** | O aplicativo ignora o arquivo se a cópia anterior ainda estiver no local esperado. |
| **Ignorar arquivos de mídia já importados, mesmo que tenham sido excluídos** | O aplicativo ignora o arquivo mesmo que a cópia anterior não esteja mais no local esperado. Assim, as fotos que você excluiu de propósito não voltam a aparecer. |
| **Ignorar arquivos duplicados, independentemente de haver ou não informações sobre a importação** | Mesmo sem histórico, o aplicativo verifica o arquivo que está no local previsto. Ele compara o tamanho, a data e a hora da última modificação e, quando disponível, o nome original. |

A verificação de duplicatas também funciona entre pastas e dispositivos diferentes.
O aplicativo não compara o conteúdo dos arquivos.
Se duas fotos diferentes puderem ter o mesmo nome, tamanho, data e hora de modificação, desmarque **Ignorar arquivos duplicados** antes da importação.

**Para recuperar uma foto que você excluiu do computador por engano**, reconecte o dispositivo que contém o original e selecione a mesma pasta de destino e a mesma opção de organização.
Desmarque **Ignorar arquivos de mídia já importados, mesmo que tenham sido excluídos**.
Mantenha marcada a opção **Ignorar arquivos de mídia já importados, caso ainda estejam presentes** e clique em **Iniciar**.
Outros arquivos desse dispositivo que estejam faltando na pasta de destino também poderão ser importados novamente.

Se você moveu ou renomeou arquivos ou mudou a forma de organizá-los, o aplicativo talvez não os encontre mais no local esperado.

## Progresso e interrupções

A barra fica em movimento enquanto o aplicativo prepara a importação, examina as pastas, faz transferências curtas ou remove arquivos temporários.
Quando o tempo acumulado de cópia dos arquivos de uma pasta ultrapassa dez segundos, a barra mostra a porcentagem concluída **nessa pasta**.
A barra de título também mostra quantos arquivos já foram importados.

Para interromper a importação, clique em **Parar** e aguarde até que o aplicativo termine de remover os arquivos temporários.
Os arquivos já importados permanecem na pasta de destino.
Para continuar mais tarde, selecione o mesmo dispositivo, a mesma pasta de destino e a mesma opção de organização, mantenha marcadas as três opções “Ignorar” e clique em **Iniciar**.
Se a transferência de um arquivo foi interrompida, esse arquivo será copiado novamente desde o início.

## Informações opcionais de recuperação

A opção **Adicionar informações para recuperação em caso de falhas em blocos individuais na pasta de destino** salva dados adicionais junto com as fotos e os vídeos.
Esses dados ocupam espaço em disco e podem aumentar o tempo de importação.
Para o uso diário, você pode deixar essa opção desmarcada.
Mantenha uma cópia de segurança separada das fotos e dos vídeos importantes.

Se você exibir os itens ocultos no Explorador de Arquivos, poderá encontrar os seguintes itens.

- `ImportedPhotosAndVideos.xml` registra quais arquivos foram importados.
- `ImportPhotosAndVideosFolderSettings.xml` guarda a opção de organização escolhida para a pasta.
- `RestoreInfo` contém os arquivos de recuperação se você tiver ativado a opção de recuperação.

Para preservar essas informações, mantenha os itens nos locais originais.

## Solução de problemas

- **Meu celular aparece na lista, mas o aplicativo não encontra arquivos nem pastas.** Desbloqueie o celular, permita o acesso aos arquivos e escolha **Transferência de arquivos**. Inicie a importação novamente.
- **Meu disco externo não aparece na lista de dispositivos de origem.** A unidade que contém a pasta de destino fica fora da lista. Escolha um destino em outra unidade.
- **Nenhum arquivo foi importado.** Confira o dispositivo selecionado e as opções “Ignorar”. É possível que você já tenha importado todos os arquivos compatíveis.
- **A conexão caiu.** Reconecte o dispositivo, desbloqueie-o se necessário e reinicie a importação. Os arquivos cuja cópia foi concluída já estão no destino.
- **Não encontrei uma foto na pasta do ano esperado.** Confira se há uma data no nome original do arquivo. Se o aplicativo não conseguiu determinar a data, procure a foto diretamente na pasta de destino.

---

<a name="de"></a>

# Fotos und Videos importieren

[English](#en) · [Français](#fr) · [Español](#es) · [Português (Brasil)](#pt-br) · [Deutsch](#de) · [简体中文](#zh-hans) · [日本語](#ja) · [한국어](#ko)

Mit dieser Anwendung kopieren Sie Fotos und Videos von einem Smartphone, einer Speicherkarte, einem USB-Stick oder einer externen Festplatte in einen Ordner auf Ihrem Windows-PC.
Sie können Ihre Aufnahmen nach Datum sortieren lassen, die ursprüngliche Ordnerstruktur beibehalten und bereits importierte Dateien überspringen.

**Die Originale bleiben auf dem Quellgerät.** Die Option zum Löschen der Originale nach dem Import ist in dieser Version deaktiviert.

## Ihr erster Import

1. **Öffnen Sie die Anwendung.** Falls die Anwendung noch nicht installiert ist, laden Sie `ImportPhotosAndVideos_Setup_v…exe` von der [Downloadseite](https://github.com/NataljaNeumann/ImportPhotosAndVideos/releases) herunter. Führen Sie die Datei aus und folgen Sie den Anweisungen. Wenn die Sprachauswahl erscheint, wählen Sie bitte Ihre bevorzugte Sprache.
2. **Schließen Sie Ihr Gerät an.** Entsperren Sie Ihr Smartphone und erlauben Sie den Zugriff auf Fotos und Dateien. Wenn das Smartphone nach der Verwendung der USB-Verbindung fragt, wählen Sie **Dateiübertragung**. Wenn Sie eine Speicherkarte verwenden, legen Sie diese in ein Kartenlesegerät ein.
3. **Wählen Sie den Zielordner.** Beim ersten Start schlägt die Anwendung Ihren Ordner **Bilder** vor. Über **…** können Sie einen anderen Ordner auswählen, zum Beispiel `Bilder\Familienfotos`.
4. **Wählen Sie das Quellgerät** aus der Liste aus. Die Anwendung durchsucht das Gerät nach unterstützten Dateien. Sie müssen die Ordner und Dateien nicht einzeln auswählen.
5. **Legen Sie fest, wie die Dateien abgelegt werden sollen.** Wenn Sie unsicher sind, wählen Sie **Unterordner nach Jahr erstellen** und lassen Sie die drei Optionen zum Überspringen von Dateien aktiviert.
6. **Klicken Sie auf „Start“.** Lassen Sie das Gerät angeschlossen, bis die Anwendung die Anzahl der importierten Dateien meldet. Öffnen Sie dann den Zielordner im Datei-Explorer.

Die Anwendung merkt sich Ihren Zielordner und die Importoptionen.
Für jeden Zielordner können Sie eine eigene Ordnerstruktur festlegen. Prüfen Sie deshalb nach einem Ordnerwechsel die ausgewählte Einstellung.

## Wo finde ich meine Dateien?

Angenommen, Sie haben ein Foto am **15. März 2020** aufgenommen, unter `DCIM\Camera` gespeichert und am **21. Dezember 2026** importiert.
Die Tabelle zeigt, wo Sie es innerhalb des Zielordners finden.

| Ausgewählte Option | Speicherort des Fotos |
| --- | --- |
| Direkt im angegebenen Zielordner | Im Zielordner selbst |
| Ursprünglichen Unterordner beibehalten | `DCIM\Camera` |
| Unterordner für das heutige Datum erstellen | `2026-12-21` |
| Unterordner nach Datum erstellen | `2020-03-15` |
| Unterordner nach Jahr und Monat erstellen | `2020-03` |
| Unterordner nach Jahr erstellen | `2020` |

Bei **Ursprünglichen Unterordner beibehalten** lässt die Anwendung den Laufwerksbuchstaben beziehungsweise die Speicherbezeichnung auf dem Smartphone weg, etwa **Interner Speicher** oder **SD-Karte**.

### Wie werden Name und Datum bestimmt?

Die Anwendung sucht zuerst im ursprünglichen Dateinamen nach einem Datum und dann in den Aufnahmedaten der Datei.
Findet sie dort kein Datum, verwendet sie die Datumsangaben des Geräts oder das letzte Änderungsdatum der Datei.
Aus `20200315163627.jpg` wird zum Beispiel `2020-03-15 163627.jpg`.

Lässt sich kein Datum ermitteln, behält die Datei ihren ursprünglichen Namen und liegt auch bei einer Sortierung nach Datum direkt im Zielordner.
Wenn Sie die ursprüngliche Ordnerstruktur beibehalten, liegt die Datei im entsprechenden Unterordner.

Zusammengehörige Dateien aus demselben Quellordner bleiben zusammen.
Beispielsweise erhalten `IMG_1234.JPG` und `IMG_1234.CR2` denselben Namen vor der Dateiendung. Für beide gilt das Datum des Hauptbilds.
Ist ein Name bereits vergeben und soll die Datei kopiert werden, ergänzt die Anwendung `(2)`, `(3)` und so weiter. Vorhandene Dateien bleiben erhalten.

## Welche Dateien werden übersprungen?

Für regelmäßige Importe können Sie alle drei Optionen aktiviert lassen.
Die Anwendung führt für jeden Zielordner einen eigenen Importverlauf.

| Option | Wirkung |
| --- | --- |
| **Bereits importierte Mediendateien überspringen, falls noch vorhanden** | Die Datei wird übersprungen, wenn sich die frühere Kopie noch am erwarteten Speicherort befindet. |
| **Bereits importierte Mediendateien überspringen, auch wenn sie gelöscht wurden** | Die Datei wird auch dann übersprungen, wenn die frühere Kopie am erwarteten Speicherort fehlt. So erscheinen bewusst gelöschte Fotos nicht wieder. |
| **Duplizierte Dateien überspringen – unabhängig davon, ob Informationen über einen früheren Import vorliegen oder nicht** | Auch ohne Eintrag im Importverlauf prüft die Anwendung die Datei am vorgesehenen Zielpfad. Sie vergleicht die Dateigröße und den genauen Änderungszeitpunkt. Ist der ursprüngliche Dateiname bekannt, wird auch dieser verglichen. |

Die Duplikatprüfung berücksichtigt auch Dateien aus anderen Ordnern und von anderen Geräten.
Die Dateiinhalte werden dabei nicht verglichen.
Falls zwei unterschiedliche Fotos denselben Namen, dieselbe Größe und denselben Änderungszeitpunkt haben könnten, deaktivieren Sie vor dem Import **Duplizierte Dateien überspringen**.

**Möchten Sie ein versehentlich auf dem PC gelöschtes Foto erneut importieren?**
Schließen Sie das Gerät mit dem Original wieder an und wählen Sie denselben Zielordner und dieselbe Ordnerstruktur wie zuvor.
Deaktivieren Sie **Bereits importierte Mediendateien überspringen, auch wenn sie gelöscht wurden**.
Lassen Sie **Bereits importierte Mediendateien überspringen, falls noch vorhanden** aktiviert und klicken Sie auf **Start**.
Dabei können auch andere Dateien dieses Geräts erneut importiert werden, die im Zielordner fehlen.

Nach dem Verschieben oder Umbenennen von Dateien kann es vorkommen, dass die Anwendung sie am erwarteten Ort nicht mehr findet. Das gilt auch, wenn Sie die Ordnerstruktur ändern.

## Fortschritt und Unterbrechungen

Während der Vorbereitung, der Ordnersuche und kurzer Übertragungen bewegt sich der Balken fortlaufend. Das gilt auch, während die Anwendung temporäre Dateien entfernt.
Sobald das Kopieren aus einem Ordner insgesamt länger als zehn Sekunden dauert, zeigt der Balken den Fortschritt für **diesen Ordner** in Prozent an.
In der Titelleiste sehen Sie auch, wie viele Dateien bereits importiert wurden.

Um den Import zu beenden, klicken Sie auf **Stopp** und warten Sie, bis die Anwendung die temporären Dateien entfernt hat.
Bereits importierte Dateien bleiben im Zielordner.
Wenn Sie später fortfahren möchten, wählen Sie dasselbe Gerät, denselben Zielordner und dieselbe Ordnerstruktur. Lassen Sie die drei Optionen zum Überspringen aktiviert und klicken Sie auf **Start**.
Wurde die Übertragung einer Datei unterbrochen, wird diese Datei noch einmal vollständig kopiert.

## Optionale Wiederherstellungsinformationen

Mit der Option **Zusätzliche Informationen für die Wiederherstellung bei Ausfällen einzelner Datenblöcke im Zielordner hinzufügen** speichert die Anwendung zusätzliche Daten zu Ihren Aufnahmen.
Das benötigt Speicherplatz und kann den Import verlängern.
Für den normalen Gebrauch können Sie die Option deaktiviert lassen.
Bewahren Sie von wichtigen Fotos und Videos bitte eine separate Sicherungskopie auf.

Wenn Sie im Datei-Explorer ausgeblendete Elemente anzeigen lassen, sehen Sie gegebenenfalls folgende Einträge.

- `ImportedPhotosAndVideos.xml` enthält den Importverlauf.
- `ImportPhotosAndVideosFolderSettings.xml` speichert die gewählte Ordnerstruktur für diesen Zielordner.
- `RestoreInfo` enthält die Wiederherstellungsdateien, sofern Sie diese Option aktiviert haben.

Lassen Sie diese Einträge an ihrem Speicherort, damit die Informationen erhalten bleiben.

## Hilfe bei Problemen

- **Mein Smartphone wird angezeigt, aber die Anwendung findet keine Dateien oder Ordner.** Entsperren Sie das Smartphone, erlauben Sie den Dateizugriff und wählen Sie **Dateiübertragung**. Starten Sie den Import erneut.
- **Mein externes Laufwerk fehlt in der Liste der Quellgeräte.** Das Laufwerk mit dem Zielordner wird als Quelle ausgeblendet. Wählen Sie einen Zielordner auf einem anderen Laufwerk.
- **Es wurden keine Dateien importiert.** Prüfen Sie das ausgewählte Gerät und die Optionen zum Überspringen. Möglicherweise wurden bereits alle unterstützten Dateien importiert.
- **Die Verbindung wurde unterbrochen.** Schließen Sie das Gerät wieder an, entsperren Sie es bei Bedarf und starten Sie den Import erneut. Vollständig kopierte Dateien befinden sich bereits im Zielordner.
- **Ich finde ein Foto nicht im erwarteten Jahresordner.** Prüfen Sie, ob der ursprüngliche Dateiname ein Datum enthält. Falls die Anwendung kein Datum ermitteln konnte, suchen Sie direkt im Zielordner.

---

<a name="zh-hans"></a>

# 导入照片和视频

[English](#en) · [Français](#fr) · [Español](#es) · [Português (Brasil)](#pt-br) · [Deutsch](#de) · [简体中文](#zh-hans) · [日本語](#ja) · [한국어](#ko)

您可以将手机、存储卡、U 盘或移动硬盘中的照片和视频复制到 Windows 电脑上的文件夹。
应用可以按日期整理文件，也可以保留原来的文件夹结构，还可以跳过已导入的文件。

**原始文件会保留在源设备上。** 当前版本已禁用导入后删除原始文件的选项。

## 首次导入

1. **打开应用。** 如果尚未安装，请前往[版本发布页](https://github.com/NataljaNeumann/ImportPhotosAndVideos/releases)，下载 `ImportPhotosAndVideos_Setup_v…exe`，运行该文件并按提示完成安装。如果应用提示您选择语言，请选择您常用的语言。
2. **连接设备。** 如果使用手机，请解锁手机并允许访问照片和文件。如果手机提示您选择 USB 连接方式，请选择 **文件传输**。如果使用存储卡，请将卡插入读卡器。
3. **选择目标文件夹。** 首次使用时，应用会建议使用您的“图片”文件夹。您可以单击 **…** 选择其他文件夹，例如 `图片\家庭照片`。
4. **从列表中选择源设备。** 应用会自动在设备上查找支持的媒体文件，您无需逐个选择文件夹或文件。
5. **选择文件的存放方式。** 如果不确定如何选择，建议先选择 **按年份创建子文件夹**，并保持三项“跳过”选项均已勾选。
6. **单击“开始”。** 请保持设备连接，直到应用显示已导入的文件数量。随后，您可以在文件资源管理器中打开目标文件夹查看结果。

应用会记住您的目标文件夹和导入选项。
每个目标文件夹都可以采用不同的存放方式。切换目标文件夹后，请确认当前的存放方式是否符合您的需要。

## 文件保存在哪里？

假设您在 **2020 年 3 月 15 日** 拍摄了一张照片，将它保存在 `DCIM\Camera` 中，并于 **2026 年 12 月 21 日** 导入电脑。
您可以根据下表，在目标文件夹中找到这张照片。

| 存放方式 | 照片在目标文件夹中的位置 |
| --- | --- |
| 直接存入指定的目标文件夹 | 直接保存在目标文件夹中 |
| 创建原始子文件夹 | `DCIM\Camera` |
| 创建“今日”子文件夹 | `2026-12-21` |
| 按日期创建子文件夹 | `2020-03-15` |
| 按年、月创建子文件夹 | `2020-03` |
| 按年份创建子文件夹 | `2020` |

选择 **创建原始子文件夹** 时，应用会省略盘符或手机上的存储位置名称，例如“内部存储”或“SD 卡”。

### 应用如何确定文件名和日期？

应用会先在原始文件名中查找日期，然后查看文件中记录的拍摄信息。
如果这两处都没有可用的日期，应用会使用设备提供的日期或文件的最后修改日期。
例如，`20200315163627.jpg` 会改名为 `2020-03-15 163627.jpg`。

如果无法确定日期，应用会保留原始文件名。即使您选择了按日期整理，文件也会直接保存在目标文件夹中。
如果您选择保留原始文件夹结构，文件则会保存在对应的子文件夹中。

来自同一源文件夹的关联文件会放在一起。
例如，`IMG_1234.JPG` 和 `IMG_1234.CR2` 的扩展名不同，但导入后扩展名前的名称相同，并且都按主照片的日期归档。
如果需要复制的文件与现有文件重名，应用会在文件名后加上 `(2)`、`(3)` 等编号，以免覆盖现有文件。

## 哪些文件会被跳过？

日常导入时，建议您保持以下三项均已勾选。
每个目标文件夹都有独立的导入记录。

| 选项 | 作用 |
| --- | --- |
| **跳过已导入且仍存在的文件** | 如果上次导入的文件仍在预期位置，应用就会跳过该文件。 |
| **跳过已导入的文件（即使已被删除）** | 即使预期位置已找不到上次导入的文件，应用也会跳过该文件。这样，您主动删除的照片就不会再次出现。 |
| **跳过重复文件（无论是否有导入记录）** | 即使没有导入记录，应用也会检查预定保存位置是否已有同名文件，并比较文件大小和最后修改时间。如果已知原始文件名，还会比较原始文件名。 |

即使文件来自不同的设备或文件夹，应用也会检查它们是否重复。
此项检查不会比较文件内容。
如果两张不同的照片可能具有相同的文件名、大小和修改时间，请在导入前取消勾选 **跳过重复文件（无论是否有导入记录）**。

**如果您想找回在电脑上误删的照片**，请重新连接仍存有原始照片的设备，选择与上次相同的目标文件夹和存放方式。
请取消勾选 **跳过已导入的文件（即使已被删除）**，保持 **跳过已导入且仍存在的文件** 处于勾选状态，然后单击 **开始**。
该设备上其他已从目标文件夹中删除的文件也可能会被重新导入。

如果您手动移动了文件、更改了文件名或调整了存放方式，应用可能无法在预期位置找到这些文件。

## 导入进度与中断

应用在准备导入、扫描文件夹、进行短时间传输或清理临时文件时，进度条会滚动。
从同一个文件夹复制文件的累计时间超过 10 秒后，进度条会显示 **该文件夹** 的完成百分比。
标题栏还会显示已导入的文件总数。

如需停止导入，请单击 **停止**，并等待清理完成。
已导入的文件会保留在目标文件夹中。
稍后如需继续，请选择相同的设备、目标文件夹和存放方式，保持三项“跳过”选项均已勾选，然后单击 **开始**。
传输中断的文件会从头开始复制。

## 可选的恢复信息

启用 **添加辅助信息，以便在目标文件夹出现部分数据块损坏时进行恢复** 后，应用会在照片和视频所在的文件夹中保存额外的恢复数据。
这些数据会占用额外的磁盘空间，也可能会延长导入时间。
日常使用时，您可以不勾选此项。
建议您另行备份重要的照片和视频。

在文件资源管理器中勾选“隐藏的项目”后，您可能会看到以下文件和文件夹。

- `ImportedPhotosAndVideos.xml` 记录已导入的文件。
- `ImportPhotosAndVideosFolderSettings.xml` 保存当前目标文件夹的存放方式。
- `RestoreInfo` 存放启用恢复选项后生成的恢复文件。

请将这些文件和文件夹保留在原处，以便继续使用其中的信息。

## 常见问题

- **列表中有我的手机，但应用找不到任何文件或文件夹。** 请解锁手机，允许访问文件，选择 **文件传输**，然后重新开始导入。
- **源设备列表中没有我的移动硬盘。** 应用会从列表中排除目标文件夹所在的驱动器。请选择其他驱动器上的目标文件夹。
- **导入的文件数为零。** 请检查所选设备和三项“跳过”选项。所有支持的文件可能都已导入。
- **连接中断了。** 请重新连接设备，必要时将其解锁，然后重新开始导入。已复制完成的文件仍在目标文件夹中。
- **在预期的年份文件夹中找不到照片。** 请先检查原始文件名中是否包含日期。如果应用无法确定日期，请直接在目标文件夹中查找。

---

<a name="ja"></a>

# 写真と動画の取り込み

[English](#en) · [Français](#fr) · [Español](#es) · [Português (Brasil)](#pt-br) · [Deutsch](#de) · [简体中文](#zh-hans) · [日本語](#ja) · [한국어](#ko)

スマートフォン、メモリーカード、USB メモリ、外付けドライブから、Windows パソコンのフォルダーに写真や動画をコピーできます。
日付ごとに整理したり、元のフォルダー構成を保ったり、取り込み済みのファイルをスキップしたりできます。

**元のファイルは取り込み元の機器に残ります。** このバージョンでは、取り込み後に元のファイルを削除する機能は無効になっています。

## 初めて取り込むとき

1. **アプリを開きます。** インストールが必要な場合は、[リリースページ](https://github.com/NataljaNeumann/ImportPhotosAndVideos/releases)から `ImportPhotosAndVideos_Setup_v…exe` をダウンロードし、実行して画面の案内に従ってください。言語の選択画面が表示されたら、ご希望の言語を選んでください。
2. **機器を接続します。** スマートフォンの場合は、ロックを解除して写真やファイルへのアクセスを許可してください。USB 接続の用途を尋ねられたら、**ファイル転送** を選んでください。メモリーカードの場合は、カードリーダーに挿入してください。
3. **保存先フォルダーを選びます。** 初回は「ピクチャ」フォルダーが候補として表示されます。別のフォルダーを選ぶには **…** をクリックしてください。例えば `ピクチャ\家族の写真` を指定できます。
4. **「ソースデバイス」の一覧から取り込み元を選びます。** アプリが機器内の対応ファイルを探すため、フォルダーやファイルを一つずつ選ぶ必要はありません。
5. **ファイルの整理方法を選びます。** 迷った場合は **メディアファイルの「年」ごとにサブフォルダーを作成する** を選び、ファイルをスキップする 3 つの項目にチェックを入れたままにしてください。
6. **「開始」をクリックします。** 取り込んだファイル数が表示されるまで、機器を接続したままにしてください。取り込みが終わったら、エクスプローラーで保存先フォルダーを開いてご確認ください。

アプリは保存先と取り込みの設定を記憶します。
整理方法は保存先フォルダーごとに設定できます。保存先を変更した際は、選択されている整理方法をご確認ください。

## ファイルの保存場所

例として、**2020 年 3 月 15 日** に撮影して `DCIM\Camera` に保存した写真を、**2026 年 12 月 21 日** に取り込む場合を考えます。
選択した保存先フォルダーの中で、写真は次の場所に保存されます。

| 整理方法 | 写真の保存場所 |
| --- | --- |
| 指定した保存先フォルダーに直接配置する | 保存先フォルダーの直下 |
| 元のフォルダー構造を維持してサブフォルダーを作成する | `DCIM\Camera` |
| 「今日」の日付でサブフォルダーを作成する | `2026-12-21` |
| メディアファイルの「日付」ごとにサブフォルダーを作成する | `2020-03-15` |
| メディアファイルの「年」および「月」ごとにサブフォルダーを作成する | `2020-03` |
| メディアファイルの「年」ごとにサブフォルダーを作成する | `2020` |

**元のフォルダー構造を維持してサブフォルダーを作成する** を選ぶと、ドライブ文字やスマートフォンの「内部ストレージ」「SD カード」などの名前は省略されます。

### ファイル名と日付の決まり方

アプリはまず元のファイル名から日付を探し、次にファイル内の撮影情報を調べます。
どちらからも日付を取得できない場合は、機器が提供する日付またはファイルの最終更新日を使用します。
例えば、`20200315163627.jpg` は `2020-03-15 163627.jpg` になります。

日付がわからない場合は、日付別の整理を選んでいても、元のファイル名のまま保存先フォルダーの直下に保存されます。
元のフォルダー構成を維持する設定の場合は、対応するサブフォルダーに保存されます。

取り込み元の同じフォルダーにある関連ファイルは、まとめて保存されます。
例えば、`IMG_1234.JPG` と `IMG_1234.CR2` は拡張子を除くファイル名が同じになり、どちらもメインの写真の日付で整理されます。
コピー先に同名のファイルがある場合は、既存のファイルを上書きしないように `(2)`、`(3)` のような番号が付きます。

## スキップされるファイル

通常は、次の 3 項目すべてにチェックを入れたままお使いください。
取り込み履歴は保存先フォルダーごとに記録されます。

| 設定項目 | 動作 |
| --- | --- |
| **取り込み済みのメディアファイルが残っている場合はスキップする** | 前回取り込んだファイルが本来の保存場所に残っている場合、そのファイルをスキップします。 |
| **取り込み済みのメディアファイルは、削除済みであってもスキップする** | 前回取り込んだファイルが本来の保存場所に見当たらない場合もスキップします。意図的に削除した写真を再び取り込まずに済みます。 |
| **取り込みに関する情報の有無にかかわらず、重複ファイルをスキップする** | 取り込み履歴がなくても、保存予定の場所にある同名のファイルとサイズや更新日時を比較します。元のファイル名がわかる場合は、その名前も比較します。 |

取り込み元の機器やフォルダーが異なる場合も、重複の確認が行われます。
ファイルの内容は比較しません。
異なる写真でファイル名、サイズ、更新日時がすべて一致する可能性がある場合は、取り込み前に **取り込みに関する情報の有無にかかわらず、重複ファイルをスキップする** のチェックを外してください。

**パソコンで誤って削除した写真をもう一度取り込む場合**は、元の写真が残っている機器を接続し、前回と同じ保存先と整理方法を選んでください。
**取り込み済みのメディアファイルは、削除済みであってもスキップする** のチェックを外してください。
**取り込み済みのメディアファイルが残っている場合はスキップする** にはチェックを入れたまま、**開始** をクリックしてください。
同じ機器から以前取り込んだほかのファイルも、保存先にない場合は再び取り込まれることがあります。

ファイルを移動したり、名前や整理方法を変更したりすると、アプリが本来の保存場所でファイルを見つけられないことがあります。

## 進み具合の確認と取り込みの中断

取り込みの準備中、フォルダーの検索中、短い転送の間、一時ファイルの削除中は、進行状況バーが繰り返し動きます。
同じフォルダーからのコピー時間が合計 10 秒を超えると、**そのフォルダー** の進み具合がパーセントで表示されます。
タイトルバーには取り込み済みのファイル数も表示されます。

取り込みを止めるには **停止** をクリックし、後処理が終わるまでお待ちください。
取り込み済みのファイルは保存先に残ります。
後で続ける場合は、同じ機器、保存先、整理方法を選び、スキップする 3 項目にチェックを入れたまま **開始** をクリックしてください。
転送が途中で止まったファイルは、先頭からコピーし直されます。

## 復旧用の情報を保存する場合

**保存先フォルダーにおいて、単一ブロックの障害から復旧するための情報を追加する** を選ぶと、写真や動画と一緒に復旧用のデータが保存されます。
追加のディスク容量が必要になり、取り込み時間が長くなることがあります。
通常はこの項目をオフにしたままでもお使いいただけます。
大切な写真や動画は、別途バックアップをお取りください。

エクスプローラーで隠しファイルを表示すると、次の項目が見えることがあります。

- `ImportedPhotosAndVideos.xml` には、取り込んだファイルの履歴が記録されます。
- `ImportPhotosAndVideosFolderSettings.xml` には、保存先フォルダーの整理方法が保存されます。
- `RestoreInfo` には、復旧用の情報を保存する設定にした場合に作成されるファイルが入ります。

これらの情報を引き続き利用できるように、ファイルとフォルダーは元の場所に残しておいてください。

## 困ったときは

- **スマートフォンが一覧に表示されても、ファイルやフォルダーが見つかりません。** ロックを解除し、ファイルへのアクセスを許可して **ファイル転送** を選び、もう一度取り込みを開始してください。
- **外付けドライブが取り込み元の一覧にありません。** 保存先フォルダーがあるドライブは一覧から除外されます。別のドライブに保存先を指定してください。
- **取り込んだファイル数が 0 件です。** 選択した機器とスキップの設定をご確認ください。対応するファイルがすべて取り込み済みの可能性があります。
- **接続が切れました。** 機器を接続し直し、必要に応じてロックを解除してから、取り込みを再開してください。コピーが完了したファイルは保存先に残っています。
- **撮影した年のフォルダーに写真がありません。** 元のファイル名に日付が含まれているかをご確認ください。日付を取得できなかった場合は、保存先フォルダーの直下に写真がないかご確認ください。

---

<a name="ko"></a>

# 사진 및 동영상 가져오기

[English](#en) · [Français](#fr) · [Español](#es) · [Português (Brasil)](#pt-br) · [Deutsch](#de) · [简体中文](#zh-hans) · [日本語](#ja) · [한국어](#ko)

휴대폰, 메모리 카드, USB 메모리 또는 외장 드라이브에 있는 사진과 동영상을 Windows PC의 폴더로 복사할 수 있습니다.
날짜별로 파일을 정리하거나 원래 폴더 구조를 유지할 수 있으며, 이미 가져온 파일은 건너뛸 수 있습니다.

**원본 파일은 원래 장치에 그대로 남습니다.** 이 버전에서는 가져오기를 마친 후 원본을 삭제하는 옵션이 비활성화되어 있습니다.

## 처음으로 사진과 동영상 가져오기

1. **앱을 열어 주세요.** 설치가 필요하시면 [릴리스 페이지](https://github.com/NataljaNeumann/ImportPhotosAndVideos/releases)에서 `ImportPhotosAndVideos_Setup_v…exe` 파일을 다운로드한 후 실행하고 화면의 안내에 따라 주세요. 언어 선택 화면이 나타나면 원하시는 언어를 선택해 주세요.
2. **장치를 연결해 주세요.** 휴대폰을 사용하시는 경우 잠금을 해제하고 사진과 파일에 대한 접근을 허용해 주세요. USB 연결 용도를 묻는 메시지가 나타나면 **파일 전송**을 선택해 주세요. 메모리 카드를 사용하시는 경우 카드 리더기에 넣어 주세요.
3. **대상 폴더를 선택해 주세요.** 처음에는 사용자의 **사진** 폴더가 기본값으로 표시됩니다. 다른 폴더를 선택하려면 **…** 버튼을 클릭해 주세요. 예를 들어 `사진\가족사진` 폴더를 선택할 수 있습니다.
4. **소스 장치 목록에서 파일을 가져올 장치를 선택해 주세요.** 앱이 장치에서 지원되는 파일을 찾으므로 폴더나 파일을 하나씩 선택하실 필요가 없습니다.
5. **파일 정리 방식을 선택해 주세요.** 선택이 어려우시면 **연도별 하위 폴더 생성**을 선택하고 건너뛰기 옵션 세 가지를 모두 선택한 상태로 두세요.
6. **시작 버튼을 클릭해 주세요.** 가져온 파일 수가 표시될 때까지 장치를 연결해 두세요. 작업이 끝나면 파일 탐색기에서 대상 폴더를 열어 결과를 확인하실 수 있습니다.

앱은 대상 폴더와 가져오기 설정을 기억합니다.
대상 폴더마다 정리 방식을 다르게 지정할 수 있으므로 폴더를 바꾸실 때는 선택된 정리 방식을 확인해 주세요.

## 파일은 어디에 저장되나요?

예를 들어 **2020년 3월 15일**에 촬영해 `DCIM\Camera` 폴더에 저장한 사진을 **2026년 12월 21일**에 가져온다고 가정해 보겠습니다.
선택한 대상 폴더 안에서 사진이 저장되는 위치는 다음과 같습니다.

| 정리 방식 | 사진이 저장되는 위치 |
| --- | --- |
| 지정된 대상 폴더에 직접 저장 | 대상 폴더에 바로 저장 |
| 원본 하위 폴더 생성 | `DCIM\Camera` |
| 오늘 날짜의 하위 폴더 생성 | `2026-12-21` |
| 날짜별 하위 폴더 생성 | `2020-03-15` |
| 연도 및 월별 하위 폴더 생성 | `2020-03` |
| 연도별 하위 폴더 생성 | `2020` |

**원본 하위 폴더 생성**을 선택하면 드라이브 문자나 휴대폰의 **내부 저장소**, **SD 카드** 같은 저장소 이름은 폴더 경로에서 제외됩니다.

### 파일 이름과 날짜는 어떻게 정해지나요?

앱은 먼저 원래 파일 이름에서 날짜를 찾고, 이어서 파일에 기록된 촬영 정보를 확인합니다.
두 곳 모두에서 날짜를 찾을 수 없으면 장치가 제공하는 날짜나 파일을 마지막으로 수정한 날짜를 사용합니다.
예를 들어 `20200315163627.jpg` 파일의 이름은 `2020-03-15 163627.jpg`로 바뀝니다.

날짜를 확인할 수 없는 파일은 날짜별 정리를 선택하셨더라도 원래 이름으로 대상 폴더에 바로 저장됩니다.
원래 폴더 구조를 유지하도록 설정하신 경우에는 해당 하위 폴더에 저장됩니다.

같은 원본 폴더에 있는 관련 파일은 함께 저장됩니다.
예를 들어 `IMG_1234.JPG` 파일과 `IMG_1234.CR2` 파일은 확장자를 제외한 이름이 같아지며, 두 파일 모두 대표 사진의 날짜를 기준으로 정리됩니다.
복사할 파일과 이름이 같은 파일이 이미 있으면 기존 파일을 덮어쓰지 않도록 이름 뒤에 `(2)`, `(3)` 등의 번호가 붙습니다.

## 어떤 파일을 건너뛰나요?

일상적으로 사진을 가져오실 때는 아래 세 가지 옵션을 모두 선택해 두시는 것이 좋습니다.
가져오기 기록은 대상 폴더별로 관리됩니다.

| 옵션 | 동작 |
| --- | --- |
| **이미 가져온 미디어 파일이 그대로 남아 있는 경우 건너뛰기** | 이전에 가져온 파일이 예상 위치에 남아 있으면 해당 파일을 건너뜁니다. |
| **이미 가져온 미디어 파일이 삭제되었더라도 건너뛰기** | 이전에 가져온 파일이 예상 위치에 없어도 건너뜁니다. 일부러 삭제한 사진이 다시 나타나는 것을 방지할 수 있습니다. |
| **가져오기 기록 여부와 관계없이 중복 파일 건너뛰기** | 가져오기 기록이 없어도 저장할 위치에 같은 이름의 파일이 있으면 크기와 마지막 수정 날짜 및 시간을 비교합니다. 원래 파일 이름을 알 수 있으면 그 이름도 비교합니다. |

서로 다른 장치나 폴더에서 가져온 파일도 중복 여부를 확인합니다.
파일의 내용은 비교하지 않습니다.
서로 다른 사진의 이름, 크기, 수정 날짜와 시간이 모두 같을 수 있다면 가져오기 전에 **가져오기 기록 여부와 관계없이 중복 파일 건너뛰기** 옵션을 해제해 주세요.

**PC에서 실수로 삭제한 사진을 다시 가져오려면** 원본이 남아 있는 장치를 다시 연결하고 이전과 같은 대상 폴더와 정리 방식을 선택해 주세요.
**이미 가져온 미디어 파일이 삭제되었더라도 건너뛰기** 옵션을 해제해 주세요.
**이미 가져온 미디어 파일이 그대로 남아 있는 경우 건너뛰기** 옵션은 선택한 상태로 두고 **시작** 버튼을 클릭해 주세요.
같은 장치에서 이전에 가져왔지만 대상 폴더에 더 이상 없는 다른 파일도 다시 복사될 수 있습니다.

파일을 옮기거나 이름을 변경하면 앱이 예상 위치에서 파일을 찾지 못할 수 있습니다. 정리 방식을 바꾼 경우에도 마찬가지입니다.

## 진행 상황 확인 및 가져오기 중지

가져오기를 준비하거나 폴더를 검색할 때, 전송 시간이 짧을 때, 임시 파일을 정리할 때는 진행 표시줄이 계속 움직입니다.
한 폴더에서 파일을 복사한 시간이 총 10초를 넘으면 **해당 폴더**의 진행률이 백분율로 표시됩니다.
제목 표시줄에는 지금까지 가져온 파일 수도 표시됩니다.

가져오기를 멈추려면 **중지** 버튼을 클릭하고 정리가 끝날 때까지 기다려 주세요.
이미 가져온 파일은 대상 폴더에 남습니다.
나중에 계속하려면 같은 장치, 대상 폴더, 정리 방식을 선택하고 건너뛰기 옵션 세 가지를 모두 선택한 상태에서 **시작** 버튼을 클릭해 주세요.
전송이 중단된 파일은 처음부터 다시 복사됩니다.

## 복구 정보 저장 옵션

**대상 폴더 내 단일 블록 오류 발생 시 복구를 위한 정보 추가** 옵션을 선택하면 사진과 동영상이 있는 폴더에 복구용 데이터가 추가로 저장됩니다.
디스크 공간이 더 필요하며 가져오는 시간이 길어질 수 있습니다.
평소에는 이 옵션을 꺼 두셔도 됩니다.
중요한 사진과 동영상은 별도로 백업해 주세요.

파일 탐색기에서 숨긴 항목을 표시하면 다음 항목이 보일 수 있습니다.

- `ImportedPhotosAndVideos.xml` 파일에는 가져온 파일의 기록이 저장됩니다.
- `ImportPhotosAndVideosFolderSettings.xml` 파일에는 해당 대상 폴더의 정리 방식이 저장됩니다.
- `RestoreInfo` 폴더에는 복구 옵션을 켰을 때 생성되는 복구 파일이 저장됩니다.

이 정보를 계속 사용하시려면 해당 파일과 폴더를 원래 위치에 그대로 두세요.

## 문제 해결

- **휴대폰이 목록에 표시되지만 파일이나 폴더를 찾을 수 없습니다.** 휴대폰의 잠금을 해제하고 파일 접근을 허용한 다음 **파일 전송**을 선택해 주세요. 그 후 가져오기를 다시 시작해 주세요.
- **외장 드라이브가 소스 장치 목록에 없습니다.** 대상 폴더가 있는 드라이브는 목록에서 제외됩니다. 다른 드라이브에 있는 폴더를 대상으로 선택해 주세요.
- **가져온 파일 수가 0개입니다.** 선택한 장치와 건너뛰기 설정을 확인해 주세요. 지원되는 파일을 이미 모두 가져왔을 수 있습니다.
- **연결이 끊어졌습니다.** 장치를 다시 연결하고 필요한 경우 잠금을 해제한 후 가져오기를 다시 시작해 주세요. 복사가 끝난 파일은 이미 대상 폴더에 저장되어 있습니다.
- **예상한 연도 폴더에 사진이 없습니다.** 원래 파일 이름에 날짜가 들어 있는지 확인해 주세요. 날짜를 확인할 수 없는 사진은 대상 폴더 바로 아래에서 찾아보세요.
