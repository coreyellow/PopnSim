//Code for FpsCounter (Container)
using Gum.Converters;
using Gum.DataTypes;
using Gum.Managers;
using Gum.Wireframe;
using GumRuntime;
using MonoGameGum;
using MonoGameGum.GueDeriving;
using RenderingLibrary.Graphics;
using System.Linq;
namespace Content.Components;
partial class FpsCounter : global::Gum.Forms.Controls.FrameworkElement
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
            var visual = new global::MonoGameGum.GueDeriving.ContainerRuntime();
            var element = ObjectFinder.Self.GetElementSave("FpsCounter") ?? throw new System.InvalidOperationException("Could not find an element named FpsCounter - did you forget to load a Gum project?");
            element.SetGraphicalUiElement(visual, RenderingLibrary.SystemManagers.Default);
            if(createForms) visual.FormsControlAsObject = new FpsCounter(visual);
            return visual;
        });
        global::Gum.Forms.Controls.FrameworkElement.DefaultFormsTemplates[typeof(FpsCounter)] = template;
        ElementSaveExtensions.RegisterGueInstantiation("FpsCounter", () => 
        {
            var gue = template.CreateContent(null, true) as InteractiveGue;
            return gue;
        });
    }
    public RectangleRuntime RectangleInstance { get; protected set; }
    public TextRuntime FpsText { get; protected set; }
    public TextRuntime BaseText { get; protected set; }

    public FpsCounter(InteractiveGue visual) : base(visual)
    {
    }
    public FpsCounter()
    {



    }
    protected override void ReactToVisualChanged()
    {
        base.ReactToVisualChanged();
        RectangleInstance = this.Visual?.GetGraphicalUiElementByName("RectangleInstance") as global::MonoGameGum.GueDeriving.RectangleRuntime;
        FpsText = this.Visual?.GetGraphicalUiElementByName("FpsText") as global::MonoGameGum.GueDeriving.TextRuntime;
        BaseText = this.Visual?.GetGraphicalUiElementByName("BaseText") as global::MonoGameGum.GueDeriving.TextRuntime;
        CustomInitialize();
    }
    //Not assigning variables because Object Instantiation Type is set to By Name rather than Fully In Code
    partial void CustomInitialize();
}
