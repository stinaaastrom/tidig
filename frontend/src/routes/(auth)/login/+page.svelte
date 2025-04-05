<script lang="ts">
    import type { PageData } from './$types';

    let { data }: { data: PageData } = $props();
</script>


<div class="h-full flex justify-center items-center ">
    <form action="?/login" method="POST" class="flex flex-col gap-3 bg-base-200 p-5 rounded-md">
        <div>
            <label for="liuid">Liuid: </label>
            <input name="liuid" type="text" class="bg-base-100">
        </div>
        
        <select name="role">
            <option value="user">Användare</option>
            <option value="admin">Administratör</option>
        </select>
        <button class="btn btn-primary">Login</button>
    </form>
</div>
