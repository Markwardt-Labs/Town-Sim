namespace Markwardt.TownSim;

/// <summary>What the newcomers say only at one hour of the day.</summary>
internal sealed partial class Catalog
{
    private readonly string townHourTalk =
        """
        pilar|Dawn|The reading room is cold at first light, and the pages smell of the night before. I open every window.
        pilar|Midday|Noon in the stacks is the quietest hour. Somebody always sleeps over a book, and I never wake them.
        pilar|LateAfternoon|The light through the east shelves goes gold about now. I stop shelving to watch it, every day.
        pilar|Dusk|At dusk I read the last chapter of whatever is nearest. It is a bad habit and my favorite one.
        pilar|Night|I lock up and leave one lamp on, for the book that is still being thought about.
        thessaly|Dawn|The slates are cold and the chalk is dry. The first child is always here before me, and I let them have the bell.
        thessaly|Midday|Noon, and every child in the room is a clock that has stopped. Lunch will start them again.
        thessaly|LateAfternoon|The long afternoon is for stories. Sums are done and nobody is any longer pretending otherwise.
        thessaly|Dusk|I wipe the slates at dusk. Everything wrong is gone by morning, which is the best thing about slates.
        thessaly|Night|I mark the last page by lamplight and hear, as every night, the small footsteps that are no longer there.
        mercy|Dawn|Dawn is when the sick are most honest. I take the first round before the town starts pretending to be well.
        mercy|Midday|Noon is for the clinic door open and the kettle on. Most of my work is tea and listening.
        mercy|LateAfternoon|The afternoon lull. Someone always remembers an ache just as I sit down. I do not mind it.
        mercy|Dusk|At dusk I sort the herbs and note which jars are low. A clinic is mostly a list kept up to date.
        mercy|Night|I sleep lightly, one ear to the door. It is a habit, and the town is better for it.
        garrick|Dawn|The ledger is open before the shutters. A day begins with what is owed, and I find it a calming start.
        garrick|Midday|Noon is the hour of the long counter. Everyone has an opinion and a coin, and I take both.
        garrick|LateAfternoon|The afternoon is for sums. I like them quiet, and they like me exact. It is a good arrangement.
        garrick|Dusk|I close the book at dusk and never carry a figure home. That is a rule I keep, mostly.
        garrick|Night|After dark I count what I did not spend. It is a smaller sum than it should be and it makes me smile.
        nerys|Dawn|The tide is out at dawn and the boats lie on their sides like tired dogs. I check each line twice.
        nerys|Midday|At midday the harbor is all glare and gull. Nothing good was ever decided in it, and everything is done.
        nerys|LateAfternoon|The afternoon wind turns and the flags all lean the other way. I time my day by it.
        nerys|Dusk|Dusk on the water is the reason I never retired. I watch it until the last sail is in.
        nerys|Night|At night the harbor office is a lamp, a chart and a kettle. That is enough for anyone.
        osric|Dawn|From the tower at dawn the whole valley is a map no one has finished drawing. I add a little each day.
        osric|Midday|The noon watch is the dull one. Nothing moves, and I have learned that is the point of watching.
        osric|LateAfternoon|The afternoon is the hour for counting smoke. Every chimney is a person, and I know them all.
        osric|Dusk|At dusk I light the lamp at the top of the stair. It is the only duty I have never once resented.
        osric|Night|The night watch is a long, kind silence. I would not trade it, and I have been offered.
        wynn|Dawn|The first loaves are out before the sun is. I leave the door open so the street smells like morning.
        wynn|Midday|The noon rush is a very pleasant sort of chaos. I have flour in my hair and everybody has a roll.
        wynn|LateAfternoon|The afternoon batch is the one I bake for myself. Nobody has noticed, and I like that very much.
        wynn|Dusk|At dusk the oven ticks as it cools. I sit by it. It is the best chair, and it is not a chair.
        wynn|Night|The dough rises in the dark, and I think of nothing. It is a lovely sort of work, doing nothing together.
        calla|Dawn|A stage at dawn is a bare floor and a promise. I walk it once, in my socks, before anyone arrives.
        calla|Midday|At noon I rehearse alone, to nobody, with the worst lines. It is the best practice there is.
        calla|LateAfternoon|The afternoon is for costumes. A hem is a small, honest thing in a business of large lies.
        calla|Dusk|At dusk the lights go up and the whole square becomes a play. I like to be early for it.
        calla|Night|The curtain is down and the house is dark. I sit in the third row and applaud nobody, very quietly.
        """;

    private List<HourLine> TownHours()
        => [.. townHourTalk.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(row => row.Split('|')).Select(parts => new HourLine(parts[0], Enum.Parse<HourWindow>(parts[1]), parts[2]))];
}
