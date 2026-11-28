namespace GameChangers.Endings
{
    public static class DoorPresence
    {
        public static int Count(bool first, bool second) => (first ? 1 : 0) + (second ? 1 : 0);
    }
}
