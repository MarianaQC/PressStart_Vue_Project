import type { User } from "../models/User";
import { users as seedUsers } from "./UserData";

const USERS_KEY = "users";
const SESSION_KEY = "session";

function loadUsers(): User[] {
    const raw = localStorage.getItem(USERS_KEY);
    if (raw) return JSON.parse(raw);

    // Seed inicial (admin + user)
    localStorage.setItem(USERS_KEY, JSON.stringify(seedUsers));
    return [...seedUsers];
}

function saveUsers(users: User[]) {
    localStorage.setItem(USERS_KEY, JSON.stringify(users));
}

export class AuthService {
    static login(name: string, email: string): User | null {
        const users = loadUsers();
        const n = name.trim().toLowerCase();
        const e = email.trim().toLowerCase();

        const user = users.find(
            (u) => u.name.toLowerCase() === n && u.email === e
        );

        if (!user) return null;

        localStorage.setItem(SESSION_KEY, JSON.stringify(user));
        return user;
    }

    static register(name: string, email: string): User | null {
        const users = loadUsers();
        const n = name.trim();
        const e = email.trim().toLowerCase();

        if (n.length < 2) return null;
        if (!e.includes("@")) return null;

        const exists = users.some((u) => u.email === e);
        if (exists) return null;

        const nextId = users.length
            ? Math.max(...users.map((u) => u.id)) + 1
            : 1;

        const newUser: User = {
            id: nextId,
            name: n,
            email: e,
            role: "User",
        };

        users.push(newUser);
        saveUsers(users);

        localStorage.setItem(SESSION_KEY, JSON.stringify(newUser));
        return newUser;
    }

    static getUsers(): User[] {
        return loadUsers();
    }

    static getSession(): User | null {
        const raw = localStorage.getItem(SESSION_KEY);
        return raw ? JSON.parse(raw) : null;
    }

    static logout() {
        localStorage.removeItem(SESSION_KEY);
    }
}
