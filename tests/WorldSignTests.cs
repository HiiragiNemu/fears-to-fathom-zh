using System;
using UnityEngine;

namespace Magius {
public sealed partial class Clues {
    // A printed English sign in the world is not a UI button.
    // Simulate even a close, sustained direct hit, not just a passing glance.
    static void CheckWorldSigns() {
        int start=count, prior=fails;
        Pick("en");
        Init(1,true);
        var samples=new[] {
            Prop(null,"Pavement ends","PAVEMENT ENDS"),
            Prop(null,"SignPost30","HDMaximum-30-Decay"),
            Prop(null,"Box002","signboard"),
            Prop(null,"GasPump 2","GasPump_2"),
            Prop(null,"Blackboard_1","OutDetail_1"),
            Prop(null,"Brand_1","OutDetail_1"),
            Prop(null,"Flyer_1","OutDetail_1"),
            Prop(null,"Flyer_3","OutDetail_1"),
            Prop(null,"WetFloor_fxi59q","WetFloor_fxi59q_a")
        };
        var food=Bag(1);
        Aim(food,1.22f);
        Test("approach","");Test("grocery","PATPAT",.41f);
        Aim(samples[0],.8f);Test("clear-on-sign","",.016f);
        foreach(var item in samples){
            Aim(item,.8f);
            Test("sign:"+item.name,"");
            Test("held:"+item.name,"",1.2f);
        }
        foreach(int level in new[]{2,3}){
            Init(level,true,true);
            var warning=Prop(null,"flyer","Not approved for occupacy");
            var ordinary=new[]{
                Prop(null,"A_Newspaper","Additional_SmallProps"),
                Prop(null,"Motelsign_2","Motelsign"),
                Prop(null,"Sign_Vacancy","Motelsign_off"),
                Prop(null,"flyer","OutDetail_1"),
                Prop(null,"flyer ripped","ordinary paper"),
                Prop(null,"LP","ordinary bottle")
            };
            Aim(warning,1.1f);Test("notice","禁止入住");
            Aim(ordinary[0],.9f);Test("clear-on-newsprint","",.016f);
            foreach(var item in ordinary){
                Aim(item,.9f);Test("motel:"+item.name,"");Test("held:"+item.name,"",1.2f);
            }
            var bottle=Prop(null,level==2?"LP":"Pills","Pills");
            Aim(bottle,1.1f);Test("medicine","药瓶标签");
            Aim(ordinary[1],.9f);Test("clear-on-neon","",.016f);
        }
        Console.WriteLine("WORLD-SIGNS\t"+(count-start)+"\t"+(fails-prior));
    }
}
}
