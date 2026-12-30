using BotWorld.wit.Imports.magnetar.bot;
using MagnetarWrapper.Core;

#if (startingFiles == 'example')
// Namespace MUST be BotWorld.Exports as wit-bindgen generates a static call there.
#endif
#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace BotWorld.Exports;
#pragma warning restore IDE0130 // Namespace does not match folder structure

#if (startingFiles == 'example')
// You can use using statements to simplify calls to IIoImports, which is the code generated
// class of all methods used to interact with Magnetar.
using Vector = IIoImports.Vector;

// Class name MUST be BotWorldExportsImplt as wit-bindgen generates a static call to this class.
#endif
public class BotWorldExportsImpl : IBotWorldExports
{
#if (startingFiles == 'example')
    /// <summary>
    /// Called every tick.
    /// </summary>
#endif
    public static void Tick()
    {
        // Your code here.
#if (startingFiles == 'example')
        // Calling Sleep() will pause execution, magnetar will simulate the next tick,
        // and execution will resume from here with a maintained stack frame.
        //
        // If you return from Tick(), the game will simply call Tick() again next tick.
        // Either way of interacting with magnetar is correct.
        //
        // For more information and full documentation, go to: https://magnetar.gniady.dev/docs.
        IIoImports.Sleep();

        // You can print information in the console by simply calling C#'s usual console logging method:
        Console.WriteLine("Hi from MagnetarWrapper!");

        // It is recommended to wrap all debug calls in a preprocessor directive checking
        // for DEBUG to avoid expensive debug calls during gameplay (string manipulation in particular costs
        // a lot of fuel for no benefit if the debug call is never actually made or shown).
//-:cnd:noEmit
#if DEBUG
        // You can use the debug wrapper, make your own, or call the raw generated methods to call debug methods.
        // A helper vector class is also provided for basic vector operations on the existing structs provided 
        // by the game. The reason to use them against System.Numerics.Vector2 is that those are made of 
        // single-precision floating point numbers, while the vector struct is made of double-precision ones.
        Debug.Vector(new Vector(1, 0)).Red().TTL(100).Draw();
#endif
//+:cnd:noEmit

        // Before the end of the tick, or a Sleep() call, you may submit your inputs to Magnetar.
        // Note that if you do not call any inputs, they maintain the value from the previous tick.
        const byte thrusterForwards = 0;
        IIoImports.SetThrust(thrusterForwards, 50f);

        // You can get the amount of fuel used in the previous frame with the following method call.
        // Fuel here refers to WASM fuel, i.e. the amount of code instructions you're allowed to run
        // before the game thinks your code is too complex/ran into an infinite loop.
        //
        // Each bot starts with 20 million fuel units, and each frame you can gain up to a million back.
        // Note that C# consumes some quantity of fuel when it initializes on the first tick. If you
        // are worried about hitting the fuel limit on the first tick, wait it out, you will recover all
        // fuel in at most 20 ticks. You can write to a debug file (see documentation for details) to
        // find out how much fuel and memory you are using if you are running out of fuel.
        Console.WriteLine($"Fuel used last tick: {IIoImports.GetLastTickFuelUsed()}");
#endif
    }
}