<script setup lang="ts">
import { computed } from "vue";
import { useRouter } from "vue-router";
import { AuthService } from "@/services/AuthService";

const router = useRouter();

const session = AuthService.getSession();
if (!session) router.replace("/login");

const isAdmin = computed(() => session?.role === "Admin");
const users = computed(() => AuthService.getUsers());

// imágenes quemadas en código
const img1 = "https://picsum.photos/seed/riwi-1/900/450";
const img2 = "https://picsum.photos/seed/riwi-2/900/450";

function logout() {
  AuthService.logout();
  router.push("/login");
}
</script>

<template>
  <div>
    <!-- Navbar -->
    <nav class="navbar navbar-expand-lg bg-body-tertiary border-bottom">
      <div class="container">
        <span class="navbar-brand fw-semibold">First Login</span>

        <div class="d-flex align-items-center gap-3 ms-auto">
          <div class="text-end">
            <div class="fw-semibold">{{ session?.name }}</div>
            <div class="small text-muted">
              {{ session?.role }} · {{ session?.email }}
            </div>
          </div>

          <button class="btn btn-outline-danger btn-sm" @click="logout">
            Logout
          </button>
        </div>
      </div>
    </nav>

    <div class="container py-4">
      <!-- Admin -->
      <div v-if="isAdmin">
        <div class="d-flex align-items-center justify-content-between mb-3">
          <h4 class="mb-0">Usuarios registrados</h4>
          <span class="badge text-bg-primary">
            Total: {{ users.length }}
          </span>
        </div>

        <div class="card shadow-sm border-0">
          <div class="table-responsive">
            <table class="table table-hover mb-0 align-middle">
              <thead class="table-light">
              <tr>
                <th style="width: 80px;">ID</th>
                <th>Nombre</th>
                <th>Email</th>
                <th style="width: 120px;">Rol</th>
              </tr>
              </thead>
              <tbody>
              <tr v-for="u in users" :key="u.id">
                <td class="text-muted">{{ u.id }}</td>
                <td class="fw-semibold">{{ u.name }}</td>
                <td>{{ u.email }}</td>
                <td>
                    <span
                        class="badge"
                        :class="u.role === 'Admin'
                        ? 'text-bg-dark'
                        : 'text-bg-secondary'"
                    >
                      {{ u.role }}
                    </span>
                </td>
              </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>

      <!-- User -->
      <div v-else>
        <h4 class="mb-3">Imágenes</h4>

        <div class="row g-3">
          <div class="col-12 col-lg-6">
            <div class="card shadow-sm border-0 overflow-hidden">
              <img :src="img1" class="img-fluid" alt="Imagen 1" />
            </div>
          </div>

          <div class="col-12 col-lg-6">
            <div class="card shadow-sm border-0 overflow-hidden">
              <img :src="img2" class="img-fluid" alt="Imagen 2" />
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
