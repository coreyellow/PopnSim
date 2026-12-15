//Code for Custom/ProgressBar (Container)
using Gum;
using Gum.Converters;
using Gum.DataTypes;
using Gum.GueDeriving;
using Gum.Managers;
using Gum.Wireframe;
using GumRuntime;
using RenderingLibrary.Graphics;
using System.Linq;
namespace Content.Components.Custom;
[global::Gum.DataTypes.GumElement("Custom/ProgressBar")]
partial class ProgressBar : global::Gum.Forms.Controls.FrameworkElement
{
    #if UNITY_5_3_OR_NEWER && !GUM_NO_UNITY_ENGINE
    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    #else
    [System.Runtime.CompilerServices.ModuleInitializer]
    #endif
    public static void RegisterRuntimeType()
    {
        var template = new global::Gum.Forms.VisualTemplate((vm, createForms) =>
        {
            var visual = new global::Gum.GueDeriving.ContainerRuntime();
            var element = ObjectFinder.Self.GetRequiredElementSave("Custom/ProgressBar");
            element.SetGraphicalUiElement(visual, RenderingLibrary.SystemManagers.Default);
            if(createForms) visual.FormsControlAsObject = new ProgressBar(visual);
            return visual;
        });
        global::Gum.Forms.Controls.FrameworkElement.DefaultFormsTemplates[typeof(ProgressBar)] = template;
        ElementSaveExtensions.RegisterGueInstantiation("Custom/ProgressBar", () => 
        {
            var gue = template.CreateContent(null, true) as InteractiveGue;
            return gue;
        });
    }
    public RectangleRuntime Border { get; protected set; }
    public ContainerRuntime Bar { get; protected set; }
    public RectangleRuntime RectangleInstance { get; protected set; }

    public float Percentage
    {
        get => RectangleInstance.Width;
        set => RectangleInstance.Width = value;
    }

    public ProgressBar(InteractiveGue visual) : base(visual)
    {
    }
    public ProgressBar()
    {



    }
    protected override void ReactToVisualChanged()
    {
        base.ReactToVisualChanged();
        Border = this.Visual?.GetGraphicalUiElementByName("Border") as global::Gum.GueDeriving.RectangleRuntime;
        Bar = this.Visual?.GetGraphicalUiElementByName("Bar") as global::Gum.GueDeriving.ContainerRuntime;
        RectangleInstance = this.Visual?.GetGraphicalUiElementByName("RectangleInstance") as global::Gum.GueDeriving.RectangleRuntime;
        CustomInitialize();
    }
    //Not assigning variables because Object Instantiation Type is set to By Name rather than Fully In Code
    partial void CustomInitialize();
}
