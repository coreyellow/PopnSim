//Code for SongSelectScreen/ChartRow (SongSelectScreen/SongWheelRow)
using Content.Components.SongSelectScreen;
using Gum;
using Gum.Converters;
using Gum.DataTypes;
using Gum.GueDeriving;
using Gum.Managers;
using Gum.StateAnimation.Runtime;
using Gum.Wireframe;
using GumRuntime;
using RenderingLibrary.Graphics;
using System.Linq;
namespace Content.Components.SongSelectScreen;
[global::Gum.DataTypes.GumElement("SongSelectScreen/ChartRow")]
partial class ChartRow : SongWheelRow
{
    #if UNITY_5_3_OR_NEWER && !GUM_NO_UNITY_ENGINE
    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    #else
    [System.Runtime.CompilerServices.ModuleInitializer]
    #endif
    public static new void RegisterRuntimeType()
    {
        var template = new global::Gum.Forms.VisualTemplate((vm, createForms) =>
        {
            var visual = new global::Gum.GueDeriving.ContainerRuntime();
            var element = ObjectFinder.Self.GetRequiredElementSave("SongSelectScreen/ChartRow");
            element.SetGraphicalUiElement(visual, RenderingLibrary.SystemManagers.Default);
            if(createForms) visual.FormsControlAsObject = new ChartRow(visual);
            return visual;
        });
        global::Gum.Forms.Controls.FrameworkElement.DefaultFormsTemplates[typeof(ChartRow)] = template;
        ElementSaveExtensions.RegisterGueInstantiation("SongSelectScreen/ChartRow", () => 
        {
            var gue = template.CreateContent(null, true) as InteractiveGue;
            return gue;
        });
    }
    public enum Category
    {
        Selected,
        Unselected,
    }

    Category? _categoryState;
    public Category? CategoryState
    {
        get => _categoryState;
        set
        {
            _categoryState = value;
            if(value != null)
            {
                if(Visual.Categories.ContainsKey("Category"))
                {
                    var category = Visual.Categories["Category"];
                    var state = category.States.Find(item => item.Name == value.ToString());
                    this.Visual.ApplyState(state);
                }
                else
                {
                    var category = ((global::Gum.DataTypes.ElementSave)this.Visual.Tag).Categories.FirstOrDefault(item => item.Name == "Category");
                    var state = category.States.Find(item => item.Name == value.ToString());
                    this.Visual.ApplyState(state);
                }
            }
        }
    }
    public TextRuntime SongTitleText { get; protected set; }
    public TextRuntime ArtistText { get; protected set; }
    public ContainerRuntime TextContainer { get; protected set; }


    #region Animation Fields
    public AnimationRuntime Select {get; protected set;}
    public AnimationRuntime Unselect {get; protected set;}
    #endregion
    public string ArtistLabelText
    {
        get => ArtistText.Text;
        set => ArtistText.Text = value;
    }

    public int BackgroundFillBlue
    {
        get => Background.FillBlue;
        set => Background.FillBlue = value;
    }

    public int BackgroundFillGreen
    {
        get => Background.FillGreen;
        set => Background.FillGreen = value;
    }

    public int BackgroundFillRed
    {
        get => Background.FillRed;
        set => Background.FillRed = value;
    }

    public string SongTitleLabelText
    {
        get => SongTitleText.Text;
        set => SongTitleText.Text = value;
    }

    public ChartRow(InteractiveGue visual) : base(visual)
    {
    }
    public ChartRow()
    {



    }
    protected override void ReactToVisualChanged()
    {
        base.ReactToVisualChanged();
        SongTitleText = this.Visual?.GetGraphicalUiElementByName("SongTitleText") as global::Gum.GueDeriving.TextRuntime;
        ArtistText = this.Visual?.GetGraphicalUiElementByName("ArtistText") as global::Gum.GueDeriving.TextRuntime;
        TextContainer = this.Visual?.GetGraphicalUiElementByName("TextContainer") as global::Gum.GueDeriving.ContainerRuntime;
        Select = this.Visual.GetAnimation("Select");
        Unselect = this.Visual.GetAnimation("Unselect");
        CustomInitialize();
    }
    //Not assigning variables because Object Instantiation Type is set to By Name rather than Fully In Code
    partial void CustomInitialize();
}
