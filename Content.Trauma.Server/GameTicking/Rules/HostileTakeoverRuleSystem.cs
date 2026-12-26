// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.Antag;
using Content.Shared.GameTicking;
using Content.Shared.GameTicking.Components;
using Content.Shared.GameTicking.Rules;
using Content.Shared.Mind;
using Content.Trauma.Shared.GameTicking.Rules;
using Content.Trauma.Shared.Roles;
using System.Linq;
using Content.Trauma.Shared.HostileTakeover;
using Content.Trauma.Shared.HostileTakeover.Gamerule;
using Content.Server.Roles;
using Content.Server.Mind;

namespace Content.Trauma.Server.GameTicking.Rules;

/// <summary>
/// Adds Egomaniac to the round end summary.
/// </summary>
public sealed partial class HostileTakeoverRuleSystem : GameRuleSystem<HostileTakeoverRuleComponent>
{
    [Dependency] private AntagSelectionSystem _antag = default!;
    [Dependency] private MindSystem _mind = default!;
    [Dependency] private RoleSystem _role = default!;


    protected override void AppendRoundEndText(Entity<HostileTakeoverRuleComponent> ent, ref RoundEndTextAppendEvent args)
    {
        base.AppendRoundEndText(ent, ref args);

        var sessionData = _antag.GetAntagIdentifiers(ent.Owner).ToList();

        foreach (var (mindId, data, name) in sessionData)
        {
            _role.MindHasRole<EgomaniacRoleComponent>(mind, out var role);

            args.AddLine(Loc.GetString("hostile-takeover-name", ("name", name), ("username", data.UserName)));
        }
    }
    /*
    [SubscribeLocalEvent]
    private void OnAntagSelected(Entity<MorphRuleComponent> ent, ref AfterAntagEntitySelectedEvent args)
    {
        Comp<MorphComponent>(args.EntityUid).Rule = ent;
    }*/
}
