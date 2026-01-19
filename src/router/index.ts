import { createRouter, createWebHistory } from "vue-router";
import LoginVue from "@/views/LoginVue.vue";
import RegisterVue from "@/views/RegisterVue.vue";
import UserGallery from "@/views/UserGallery.vue";
import AdminGallery from "@/views/AdminGallery.vue";
import { AuthService } from "@/services/AuthService";

const routes = [
    { path: "/", redirect: "/login" },
    { path: "/login", component: LoginVue },
    { path: "/register", component: RegisterVue },
    { path: "/user", component: UserGallery },
    { path: "/admin", component: AdminGallery },
];

export const router = createRouter({
    history: createWebHistory(),
    routes,
});

router.beforeEach((to) => {
    const session = AuthService.getSession();

    if (!session && (to.path === "/user" || to.path === "/admin")) {
        return "/login";
    }

    if (session && (to.path === "/login" || to.path === "/register")) {
        return session.role === "Admin" ? "/admin" : "/user";
    }

    if (to.path === "/admin" && session?.role !== "Admin") {
        return "/user";
    }
});
