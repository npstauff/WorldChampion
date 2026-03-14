using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class MovesetViewer : EditorWindow
{
    [MenuItem("Window/UI Toolkit/MovesetViewer")]
    public static void ShowExample()
    {
        MovesetViewer wnd = GetWindow<MovesetViewer>();
        wnd.titleContent = new GUIContent("MovesetViewer");
    }
    MoveData currentlyViewData;

    ObjectField movesetField;
    ListView leftPane;

    public void CreateGUI()
    {


        // Each editor window contains a root VisualElement object
        VisualElement root = rootVisualElement;

        movesetField = new ObjectField("Moveset");
        movesetField.objectType = typeof(Moveset);

        root.Add(movesetField);

        var splitView = new TwoPaneSplitView(0, 250, TwoPaneSplitViewOrientation.Horizontal);
        root.Add(splitView);

        leftPane = new ListView();
        splitView.Add(leftPane);



        leftPane.makeItem = () => new MoveCard();
        leftPane.bindItem = (item, index) =>
        {
            var moveset = movesetField.value as Moveset;
            if (moveset == null) return;

            List<MoveData> moves = moveset.GetAllMoves();
            (item as MoveCard)?.SetData(moves[index]);
        };

        splitView.Add(new VisualElement());

        movesetField.RegisterValueChangedCallback(evt =>
        {
            RefreshList(evt.newValue as Moveset);
        });

        if (movesetField.value is Moveset initialMoveset)
        {
            RefreshList(initialMoveset);
        }
    }

    void RefreshList(Moveset moveset)
    {
        if (moveset == null)
        {
            leftPane.itemsSource = null;
            leftPane.Rebuild();
            return;
        }

        leftPane.itemsSource = moveset.GetAllMoves();
        leftPane.Rebuild();
    }

}

public class MoveCard : VisualElement
{

    MoveData moveData;
    Image icon;
    Label title;

    public MoveCard()
    {
        style.flexDirection = FlexDirection.Row;
        style.alignItems = Align.Center;
        style.paddingLeft = 6;
        style.paddingRight = 6;
        style.height = 45;

        icon = new Image();
        icon.style.width = 18;
        icon.style.height = 18;
        icon.style.marginRight = 4;

        title = new Label();

        Add(icon);
        Add(title);
    }

    public void SetData(MoveData data)
    {
        moveData = data;
        title.text = moveData.name;
        string pref = "Assets/Sprites/EditorIcons/";
        if (data.properties.Contains(MoveProperty.Hyperarmor))
        {
            icon.image = (Texture2D)AssetDatabase.LoadAssetAtPath(pref + "hyperarmor.png", typeof(Texture2D));
        }
        else if (data.moveType == MoveType.Unique)
        {
            if (data.isStanceBreak)
            {
                icon.image = (Texture2D)AssetDatabase.LoadAssetAtPath(pref + "stancebreak.png", typeof(Texture2D));
            }
            else
            {
                icon.image = (Texture2D)AssetDatabase.LoadAssetAtPath(pref + "bash.png", typeof(Texture2D));
            }
        }
    }
}