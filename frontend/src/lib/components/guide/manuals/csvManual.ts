import type { GuideItem } from '../types';

export const csvManual: GuideItem[] = [
	{
		label: '1',
		title: 'Introduktion',
		content:
			'Välkommen till tidsrapporteringssidan. Det är här som du registrerar din tid på dina uppgifter. Du navigerar i denna manual genom att klicka på pilknapparna eller på navigeringsprickarna längst ned.'
	},
	{
		label: '2',
		title: 'Lägga till en uppgift',
		content:
			'Du lägger till en uppgift som du vill registrera tid på genom att söka efter din uppgift i sökfältet.',
		src: '/manual/csv/csv_add_task.gif',
		alt: 'bild1'
	},
	{
		label: '3',
		title: 'Ta bort en uppgift',
		content: 'Du tar bort en uppgift genom att klicka på kryssknappen på högerkanten.',
		src: '/manual/csv/csv_remove_task.gif',
		alt: 'bild2'
	},
	{
		label: '4',
		title: 'Rapportera tid',
		content:
			"\"För att rapportera tid klickar du i rutan för det aktuella datumet och skriver in tiden i formatet hh:mm. Därefter klickar du på knappen 'Spara' för att registrera tiden.",
		src: '/manual/csv/csv_report_time.gif',
		alt: 'bild3'
	},
	{
		label: '5',
		title: 'Rapportera tid',
		content:
			'Osparad tid för ett datum markeras med en orange ruta, medan felaktigt formaterad tid visas i en röd ruta.',
		src: '/manual/csv/csv_format.gif',
		alt: 'bild4'
	},
	{
		label: '6',
		title: 'Navigera',
		content:
			"Du kan navigera mellan olika månader med hjälp av pilknapparna uppe till höger. Om du inte befinner dig i den aktuella månaden visas en blå 'Idag'-knapp som låter dig snabbt återgå till nuvarande månad.",
		src: '/manual/csv/csv_navigate.gif',
		alt: 'bild5'
	},
	{
		label: '7',
		title: 'Filhantering',
		content:
			'Du kan importera och exportera dina tidsredovisningar i CSV-format med hjälp av knapparna för import och export.',
		src: '/manual/csv/csv_import_export.gif',
		alt: 'bild6'
	},
	{
		label: '8',
		title: 'Sammanfattning',
		content:
			'Du har nu gått igenom manualen för tidsrapporteringssidan. Du kan gärna gå igenom den igen eller stänga den genom att klicka på krysset uppe i högra hörnet.'
	}
];
