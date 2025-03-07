<script lang="ts">
	import { Plus } from 'lucide-svelte';
	import Uppgift from '$lib/components/uppgift/Uppgift.svelte';
</script>

<div class="flex justify-between py-4">
	<h1 class="text-xl font-bold">Uppgifter</h1>
	<button class="btn btn-square btn-primary btn-lg"><Plus /> </button>
</div>
<div class="flex flex-col gap-4">
	<Uppgift name="Programmera" count={4} activity="2908374598" date="2025-03-05" status="Aktiv" />
	<Uppgift name="Äta mat" count={4} activity="2908374598" date="2025-03-05" status="Aktiv" />
</div>
