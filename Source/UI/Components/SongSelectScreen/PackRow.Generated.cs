//Code for SongSelectScreen/PackRow (SongSelectScreen/SongWheelRow)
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
[global::Gum.DataTypes.GumElement("SongSelectScreen/PackRow")]
partial class PackRow : SongWheelRow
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
            var element = ObjectFinder.Self.GetRequiredElementSave("SongSelectScreen/PackRow");
            element.SetGraphicalUiElement(visual, RenderingLibrary.SystemManagers.Default);
            if(createForms) visual.FormsControlAsObject = new PackRow(visual);
            return visual;
        });
        global::Gum.Forms.Controls.FrameworkElement.DefaultFormsTemplates[typeof(PackRow)] = template;
        ElementSaveExtensions.RegisterGueInstantiation("SongSelectScreen/PackRow", () => 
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
    public TextRuntime ChartsetCountText { get; protected set; }
    public TextRuntime PackNameText { get; protected set; }


    #region Animation Fields
    public AnimationRuntime Select {get; protected set;}
    public AnimationRuntime Unselect {get; protected set;}
    #endregion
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

    public PackRow(InteractiveGue visual) : base(visual)
    {
    }
    public PackRow()
    {



    }
    protected override void ReactToVisualChanged()
    {
        base.ReactToVisualChanged();
        ChartsetCountText = this.Visual?.GetGraphicalUiElementByName("ChartsetCountText") as global::Gum.GueDeriving.TextRuntime;
        PackNameText = this.Visual?.GetGraphicalUiElementByName("PackNameText") as global::Gum.GueDeriving.TextRuntime;
        Select = this.Visual.GetAnimation("Select");
        Unselect = this.Visual.GetAnimation("Unselect");
        CustomInitialize();
    }
    //Not assigning variables because Object Instantiation Type is set to By Name rather than Fully In Code
    partial void CustomInitialize();
}
